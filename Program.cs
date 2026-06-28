using _Net_AI_MCP;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddSingleton<AppointmentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Initialize MCP server
var appointmentService = app.Services.GetRequiredService<AppointmentService>();

// MCP Tool: Create Appointment
app.MapPost("/mcp/tools/create-appointment", (CreateAppointmentRequest request) =>
{
    var appointment = appointmentService.CreateAppointment(
        request.Title,
        request.Description,
        request.Date,
        request.DurationMinutes,
        request.Attendee,
        request.Location
    );
    return Results.Ok(appointment);
})
.WithName("CreateAppointment")
.WithOpenApi();

// MCP Tool: List Appointments
app.MapGet("/mcp/tools/list-appointments", (DateTime? date = null) =>
{
    var appointments = date.HasValue
        ? appointmentService.GetAppointmentsByDate(date.Value)
        : appointmentService.GetAllAppointments();
    return Results.Ok(appointments);
})
.WithName("ListAppointments")
.WithOpenApi();

// MCP Tool: Get Appointment
app.MapGet("/mcp/tools/appointment/{id}", (string id) =>
{
    var appointment = appointmentService.GetAppointmentById(id);
    if (appointment == null)
        return Results.NotFound(new { message = "Appointment not found" });
    return Results.Ok(appointment);
})
.WithName("GetAppointment")
.WithOpenApi();

// MCP Tool: Update Appointment
app.MapPut("/mcp/tools/appointment/{id}", (string id, UpdateAppointmentRequest request) =>
{
    var success = appointmentService.UpdateAppointment(id, request.Title, request.Description,
        request.Date, request.DurationMinutes, request.Attendee, request.Location, request.Status);
    if (!success)
        return Results.NotFound(new { message = "Appointment not found" });
    var updated = appointmentService.GetAppointmentById(id);
    return Results.Ok(updated);
})
.WithName("UpdateAppointment")
.WithOpenApi();

// MCP Tool: Delete Appointment
app.MapDelete("/mcp/tools/appointment/{id}", (string id) =>
{
    var success = appointmentService.DeleteAppointment(id);
    if (!success)
        return Results.NotFound(new { message = "Appointment not found" });
    return Results.Ok(new { message = "Appointment deleted successfully" });
})
.WithName("DeleteAppointment")
.WithOpenApi();

// MCP Tool: Get Appointments by Attendee
app.MapGet("/mcp/tools/appointments/attendee/{attendee}", (string attendee) =>
{
    var appointments = appointmentService.GetAppointmentsByAttendee(attendee);
    return Results.Ok(appointments);
})
.WithName("GetAppointmentsByAttendee")
.WithOpenApi();

// MCP Tool: Get Available Time Slots
app.MapGet("/mcp/tools/available-slots/{date:datetime}", (DateTime date) =>
{
    var slots = appointmentService.GetAvailableTimeSlots(date);
    return Results.Ok(new { date = date.Date, availableSlots = slots });
})
.WithName("GetAvailableTimeSlots")
.WithOpenApi();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
.WithName("Health")
.WithOpenApi();

app.Run();
