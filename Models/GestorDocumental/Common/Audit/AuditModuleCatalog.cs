using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MiApp.Models.Models.GestorDocumental.Common.Audit
{
    public static class AuditModuleCatalog
    {
        public const string Docuarchi = "DOCUARCHI";
        public const string Workflow = "WORKFLOW";
        public const string Produccion = "PRODUCCION";
        public const string Radicacion = "RADICACION";
        public const string Consulta = "CONSULTA";

        private static readonly Regex WhitespaceRegex = new(@"\s+", RegexOptions.Compiled);

        private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
        {
            [Docuarchi] = Docuarchi,
            ["DA_CONSULTA_LIBRE"] = Docuarchi,
            ["DOCUARCHI CONTENEDOR"] = Docuarchi,

            [Workflow] = Workflow,
            ["WORKFLOW DOCUMENTAL"] = Workflow,
            ["WF"] = Workflow,

            [Produccion] = Produccion,
            ["GD_PRODUCCION"] = Produccion,
            ["GD PRODUCCION"] = Produccion,
            ["-GD PRODUCCION"] = Produccion,

            [Radicacion] = Radicacion,
            ["RADICACION SIMPLIFICADA"] = Radicacion,
            ["RADICACION INTERNA"] = Radicacion,
            ["RADICACION PUBLICA"] = Radicacion,
            ["RADICACIÓN SIMPLIFICADA"] = Radicacion,
            ["RADICACIÓN INTERNA"] = Radicacion,
            ["RADICACIÓN PUBLICA"] = Radicacion,

            [Consulta] = Consulta
        };

        private static readonly HashSet<string> DeleteSources = new(StringComparer.OrdinalIgnoreCase)
        {
            Docuarchi,
            Workflow,
            Produccion
        };

        public static bool TryNormalize(string? value, out string normalized)
        {
            normalized = string.Empty;
            var candidate = NormalizeInput(value);
            if (candidate.Length == 0)
            {
                return false;
            }

            if (!Aliases.TryGetValue(candidate, out var official))
            {
                return false;
            }

            normalized = official;
            return true;
        }

        public static string NormalizeOrDefault(string? value, string defaultModule)
        {
            if (TryNormalize(value, out var normalized))
            {
                return normalized;
            }

            if (string.IsNullOrWhiteSpace(value) && TryNormalize(defaultModule, out var normalizedDefault))
            {
                return normalizedDefault;
            }

            return defaultModule;
        }

        public static bool IsOfficial(string? value)
        {
            var candidate = NormalizeInput(value);
            return string.Equals(candidate, Docuarchi, StringComparison.Ordinal)
                || string.Equals(candidate, Workflow, StringComparison.Ordinal)
                || string.Equals(candidate, Produccion, StringComparison.Ordinal)
                || string.Equals(candidate, Radicacion, StringComparison.Ordinal)
                || string.Equals(candidate, Consulta, StringComparison.Ordinal);
        }

        public static bool TryNormalizeDeleteSource(string? value, out string normalized)
        {
            normalized = string.Empty;
            if (!TryNormalize(value, out var module) || !IsDeleteSourceAllowed(module))
            {
                return false;
            }

            normalized = module;
            return true;
        }

        public static bool IsDeleteSourceAllowed(string? normalized)
        {
            return DeleteSources.Contains(NormalizeInput(normalized));
        }

        private static string NormalizeInput(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var trimmed = WhitespaceRegex.Replace(value.Trim(), " ").ToUpperInvariant();
            var normalized = trimmed.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);

            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
