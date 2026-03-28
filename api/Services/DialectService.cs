using KannadaAI.Api.Models;
using System.Text.Json;

namespace KannadaAI.Api.Services;

/// <summary>
/// Loads and serves the dialect taxonomy from dialect_taxonomy.json.
/// In production extend this to use a database (e.g. EF Core / PostgreSQL).
/// </summary>
public class DialectService
{
    private readonly List<Dialect> _dialects;

    public DialectService()
    {
        // Hard-coded for now; replace with DB later
        _dialects =
        [
            new("mysuru",            "ಮೈಸೂರು ಕನ್ನಡ",    "Mysuru / Old Mysore",       ["Mysuru","Mandya","Hassan"],            ["Sanskrit","Tamil"]),
            new("north_karnataka",   "ಉತ್ತರ ಕರ್ನಾಟಕ",  "North Karnataka",            ["Dharwad","Hubli","Belagavi","Bidar"], ["Urdu","Marathi","Telugu"]),
            new("coastal_karnataka", "ಕರಾವಳಿ ಕನ್ನಡ",    "Coastal Karnataka",          ["Mangaluru","Udupi"],                  ["Tulu","Konkani","Malayalam"]),
            new("bengaluru_urban",   "ಬೆಂಗಳೂರು ಕನ್ನಡ",  "Bengaluru Urban",            ["Bengaluru Urban","Bengaluru Rural"],  ["English","Tamil","Telugu"]),
            new("kodava",            "ಕೊಡವ ಕನ್ನಡ",       "Kodava / Coorg",             ["Kodagu"],                             ["Kodava takk","Malayalam"]),
            new("border_dialects",   "ಗಡಿ ಕನ್ನಡ",        "Border Dialects",            ["Ballari","Belagavi","Kolar"],         ["Telugu","Marathi"]),
        ];
    }

    public IReadOnlyList<Dialect> GetAll() => _dialects;

    public Dialect? GetById(string id) =>
        _dialects.FirstOrDefault(d => d.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public bool IsValid(string? id) =>
        id != null && _dialects.Any(d => d.Id == id);
}
