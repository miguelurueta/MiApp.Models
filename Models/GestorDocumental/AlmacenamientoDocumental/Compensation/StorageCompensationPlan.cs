using System.Collections.Generic;

namespace MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation
{
    public sealed class StorageCompensationPlan
    {
        public List<string> ArchivosTemporales { get; init; } = new();
        public List<string> ArchivosFinales { get; init; } = new();
        public List<string> XmlTemporales { get; init; } = new();
        public List<string> XmlFinales { get; init; } = new();
        public List<string> XmlIndiceExpedienteTemporales { get; init; } = new();
        public List<string> XmlIndiceExpedienteFinales { get; init; } = new();
        public List<string> DirectoriosCreados { get; init; } = new();
    }
}
