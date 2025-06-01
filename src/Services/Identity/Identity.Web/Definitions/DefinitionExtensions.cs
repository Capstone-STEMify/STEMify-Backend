using System.Reflection;

namespace Identity.Web.Definitions;

/// <summary>
/// Definition extensions
/// </summary>
public static class DefinitionExtensions
{
	/// <summary>
	/// Add definitions
	/// </summary>
	/// <param name="builder"></param>
	/// <returns></returns>
	public static WebApplicationBuilder AddDefinitions(this WebApplicationBuilder builder)
	{
		var definitions = new List<Definition>();

		var types = Assembly.GetExecutingAssembly().GetTypes()
			.Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(Definition)));

		foreach (var type in types)
		{
			var definition = Activator.CreateInstance(type) as Definition;
			if (definition != null)
			{
				definitions.Add(definition);
			}
		}

		definitions = definitions.OrderBy(d => d.Order).ToList();

		foreach (var definition in definitions)
		{
			definition.ConfigureServices(builder.Services, builder);
		}

		builder.Services.AddSingleton(definitions as IReadOnlyCollection<Definition>);

		return builder;
	}

	/// <summary>
	/// Use definitions
	/// </summary>
	/// <param name="app"></param>
	/// <returns></returns>
	public static WebApplication UseDefinitions(this WebApplication app)
	{
		var definitions = app.Services.GetService<IReadOnlyCollection<Definition>>();
		if (definitions != null)
		{
			foreach (var definition in definitions)
			{
				definition.ConfigureApplication(app);
			}
		}

		return app;
	}
}