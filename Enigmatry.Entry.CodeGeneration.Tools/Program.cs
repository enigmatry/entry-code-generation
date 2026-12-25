using System.CommandLine;
using System.Reflection;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Enigmatry.Entry.CodeGeneration.Angular;
using Enigmatry.Entry.CodeGeneration.Rendering;
using Enigmatry.Entry.CodeGeneration.Tools.Intro;
using Enigmatry.Entry.TemplatingEngine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Enigmatry.Entry.CodeGeneration.Tools;

internal class Program
{
    private static async Task<int> Main(string[] args)
    {
        SerilogHelper.ConfigureSerilog();

        try
        {
            return await new GenerationCommand(GenerateAsync).Create().InvokeAsync(args);
        }
        catch (Exception ex)
        {
            Log.Fatal("{@ex}", ex);
            return -1;
        }
        finally
        {
            System.Console.WriteLine();
            Log.CloseAndFlush();
        }
    }

    private static async Task<int> GenerateAsync(GenerationArguments arguments)
    {
        try
        {
            new IntroGenerator().Print();

            var host = CreateHostBuilder(arguments).Build();

            using var scope = host.Services.CreateScope();
            var codeGenerator = scope.ServiceProvider.GetRequiredService<CodeGenerator>();

            await codeGenerator.Generate();
            return 0;
        }
        catch (InvalidOperationException ex)
        {
            // Generation-time configuration errors (AngularComponentsValidator) carry an
            // actionable message; the stack trace would only bury it.
            Log.Error("Code generation failed: {Message}", ex.Message);
            return -1;
        }
        catch (Exception ex)
        {
            Log.Error("Service host terminated unexpectedly!. Error: {Exception}", ex);
            return -1;
        }
    }

    private static IHostBuilder CreateHostBuilder(GenerationArguments arguments)
    {
        var builder = Host.CreateDefaultBuilder();
        return BuildHost<RazorConsoleStartup>(builder, arguments, containerBuilder => { });
    }

    private static IHostBuilder BuildHost<TStartup>(IHostBuilder builder, GenerationArguments arguments, Action<ContainerBuilder> configureContainer) where TStartup : class
    {
        var assembly = Assembly.LoadFrom(arguments.SourceAssembly);
        var options = new CodeGeneratorOptions(arguments.DestinationDirectory, assembly, arguments.EnableI18N)
        {
            Component = arguments.Component,
            Feature = arguments.Feature,
            ValidatorsPath = arguments.ValidatorsPath,
            WithStandaloneComponents = arguments.StandaloneComponents,
            WithSignals = arguments.Signals
        };

        return builder
            .UseServiceProviderFactory(new AutofacServiceProviderFactory())
            .ConfigureServices((_, services) =>
            {
                services.AddSingleton<ITemplatingEngine, RazorTemplatingEngine>();
                services.AddSingleton(options);
                services.AddSingleton<IComponentGenerator, AngularComponentGenerator>();
                services.AddSingleton<IModuleGenerator, AngularModuleGenerator>();
                services.AddSingleton<IComponentsValidator, AngularComponentsValidator>();
                services.AddSingleton<ITemplateRenderer, TemplateRenderer>();
                services.AddSingleton<ITemplateWriter, TemplateWriter>();
                services.AddSingleton<ITemplateWriterAppender, DisclaimerTemplateAppender>();
                services.AddSingleton(new AngularSettings(UiLibrary.Material));
                services.AddSingleton<CodeGenerator>();
                services.AppSerilog();
            })
            .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<TStartup>(); })
            .ConfigureContainer(configureContainer)
            .UseConsoleLifetime();
    }
}
