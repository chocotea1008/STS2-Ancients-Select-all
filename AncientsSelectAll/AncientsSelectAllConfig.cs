using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;

namespace AncientsSelectAll;

public sealed class AncientsSelectAllConfig
{
	private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	public bool Neow { get; set; } = true;

	public bool Pael { get; set; }

	public bool Tanx { get; set; }

	public bool Vakuu { get; set; }

	public bool Darv { get; set; }

	public bool Orobas { get; set; }

	public bool Tezcatara { get; set; }

	public bool Nonupeipe { get; set; }

	public string[] AdditionalEnabledAncients { get; set; } = Array.Empty<string>();

	public static string ConfigPath => Path.Combine(GetModDirectory(), "ancient_all_relics_scroll.config.json");

	public static void EnsureExists()
	{
		if (!File.Exists(ConfigPath))
		{
			new AncientsSelectAllConfig().Save();
		}
	}

	public static AncientsSelectAllConfig Load()
	{
		try
		{
			EnsureExists();
			return JsonSerializer.Deserialize<AncientsSelectAllConfig>(File.ReadAllText(ConfigPath), SerializerOptions) ?? new AncientsSelectAllConfig();
		}
		catch (Exception ex)
		{
			Log.Warn($"Failed to load {ConfigPath}: {ex.Message}");
			return new AncientsSelectAllConfig();
		}
	}

	public void Save()
	{
		Directory.CreateDirectory(GetModDirectory());
		File.WriteAllText(ConfigPath, JsonSerializer.Serialize(this, SerializerOptions));
	}

	public bool IsEnabled(AncientEventModel ancient)
	{
		return ancient switch
		{
			MegaCrit.Sts2.Core.Models.Events.Neow => Neow,
			MegaCrit.Sts2.Core.Models.Events.Pael => Pael,
			MegaCrit.Sts2.Core.Models.Events.Tanx => Tanx,
			MegaCrit.Sts2.Core.Models.Events.Vakuu => Vakuu,
			MegaCrit.Sts2.Core.Models.Events.Darv => Darv,
			MegaCrit.Sts2.Core.Models.Events.Orobas => Orobas,
			MegaCrit.Sts2.Core.Models.Events.Tezcatara => Tezcatara,
			MegaCrit.Sts2.Core.Models.Events.Nonupeipe => Nonupeipe,
			_ => IsAdditionalAncientEnabled(ancient),
		};
	}

	private bool IsAdditionalAncientEnabled(AncientEventModel ancient)
	{
		string eventId = ancient.Id.Entry;
		string typeName = ancient.GetType().Name;
		HashSet<string> enabledAncients = AdditionalEnabledAncients
			.Where(static value => !string.IsNullOrWhiteSpace(value))
			.Select(static value => value.Trim())
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
		return enabledAncients.Contains(eventId) || enabledAncients.Contains(typeName);
	}

	private static string GetModDirectory()
	{
		return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppContext.BaseDirectory;
	}
}
