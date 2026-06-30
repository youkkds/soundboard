namespace Soundboard.Core.Models;

/// <summary>
/// Representa una selección de audio para edición
/// </summary>
public class AudioSelection
{
    /// <summary>
    /// Identificador único de la selección
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Archivo de audio seleccionado
    /// </summary>
    public AudioFile AudioFile { get; set; } = null!;

    /// <summary>
    /// Tiempo de inicio en segundos
    /// </summary>
    public double StartTime { get; set; }

    /// <summary>
    /// Tiempo de fin en segundos
    /// </summary>
    public double EndTime { get; set; }

    /// <summary>
    /// Indica si la selección está activa
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Nombre de la operación a realizar
    /// </summary>
    public string Operation { get; set; } = "keep"; // keep, trim, cut

    /// <summary>
    /// Ruta de salida para el archivo editado
    /// </summary>
    public string? OutputPath { get; set; }

    /// <summary>
    /// Obtiene la duración de la selección en segundos
    /// </summary>
    public double Duration => EndTime - StartTime;

    /// <summary>
    /// Valida que la selección sea válida
    /// </summary>
    public bool IsValid()
    {
        return StartTime >= 0 && EndTime > StartTime && Duration > 0.1;
    }
}