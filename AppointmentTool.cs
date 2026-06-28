using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace _Net_AI_MCP;

/// <summary>
/// Represents an appointment with basic details
/// </summary>
public class Appointment
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("duration")]
    public int DurationMinutes { get; set; }

    [JsonPropertyName("attendee")]
    public string Attendee { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = "scheduled";
}

/// <summary>
/// Service for managing appointments
/// </summary>
public class AppointmentService
{
    private static List<Appointment> _appointments = new();

    /// <summary>
    /// Creates a new appointment
    /// </summary>
    public Appointment CreateAppointment(string title, string description, DateTime date, int durationMinutes, string attendee, string location)
    {
        var appointment = new Appointment
        {
            Title = title,
            Description = description,
            Date = date,
            DurationMinutes = durationMinutes,
            Attendee = attendee,
            Location = location,
            Status = "scheduled"
        };

        _appointments.Add(appointment);
        return appointment;
    }

    /// <summary>
    /// Gets all appointments
    /// </summary>
    public List<Appointment> GetAllAppointments()
    {
        return _appointments.OrderBy(a => a.Date).ToList();
    }

    /// <summary>
    /// Gets appointments for a specific date
    /// </summary>
    public List<Appointment> GetAppointmentsByDate(DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        return _appointments
            .Where(a => a.Date >= startOfDay && a.Date < endOfDay)
            .OrderBy(a => a.Date)
            .ToList();
    }

    /// <summary>
    /// Gets a specific appointment by ID
    /// </summary>
    public Appointment? GetAppointmentById(string id)
    {
        return _appointments.FirstOrDefault(a => a.Id == id);
    }

    /// <summary>
    /// Updates an existing appointment
    /// </summary>
    public bool UpdateAppointment(string id, string? title = null, string? description = null, 
        DateTime? date = null, int? durationMinutes = null, string? attendee = null, 
        string? location = null, string? status = null)
    {
        var appointment = GetAppointmentById(id);
        if (appointment == null)
            return false;

        if (!string.IsNullOrEmpty(title))
            appointment.Title = title;
        if (!string.IsNullOrEmpty(description))
            appointment.Description = description;
        if (date.HasValue)
            appointment.Date = date.Value;
        if (durationMinutes.HasValue)
            appointment.DurationMinutes = durationMinutes.Value;
        if (!string.IsNullOrEmpty(attendee))
            appointment.Attendee = attendee;
        if (!string.IsNullOrEmpty(location))
            appointment.Location = location;
        if (!string.IsNullOrEmpty(status))
            appointment.Status = status;

        return true;
    }

    /// <summary>
    /// Deletes an appointment
    /// </summary>
    public bool DeleteAppointment(string id)
    {
        var appointment = GetAppointmentById(id);
        if (appointment == null)
            return false;

        _appointments.Remove(appointment);
        return true;
    }

    /// <summary>
    /// Gets appointments for an attendee
    /// </summary>
    public List<Appointment> GetAppointmentsByAttendee(string attendee)
    {
        return _appointments
            .Where(a => a.Attendee.Equals(attendee, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.Date)
            .ToList();
    }

    /// <summary>
    /// Gets available time slots for a specific date
    /// </summary>
    public List<string> GetAvailableTimeSlots(DateTime date)
    {
        var dayAppointments = GetAppointmentsByDate(date);
        var busySlots = new HashSet<int>();

        foreach (var apt in dayAppointments)
        {
            var hour = apt.Date.Hour;
            for (int i = 0; i < apt.DurationMinutes; i += 30)
            {
                busySlots.Add(hour * 60 + apt.Date.Minute + i);
            }
        }

        var availableSlots = new List<string>();
        for (int hour = 9; hour < 17; hour++)
        {
            for (int minute = 0; minute < 60; minute += 30)
            {
                if (!busySlots.Contains(hour * 60 + minute))
                {
                    availableSlots.Add($"{hour:D2}:{minute:D2}");
                }
            }
        }

        return availableSlots;
    }
}

// Request/Response DTOs
public record CreateAppointmentRequest(
    string Title,
    string Description,
    DateTime Date,
    int DurationMinutes,
    string Attendee,
    string Location
);

public record UpdateAppointmentRequest(
    string? Title = null,
    string? Description = null,
    DateTime? Date = null,
    int? DurationMinutes = null,
    string? Attendee = null,
    string? Location = null,
    string? Status = null
);
