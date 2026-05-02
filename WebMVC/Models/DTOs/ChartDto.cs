namespace WebMVC.Models.DTOs;

public record DoctorWorkloadDto(string DoctorName, int AppointmentsCount);
public record AppointmentsByDateDto(string Date, int AppointmentsCount);