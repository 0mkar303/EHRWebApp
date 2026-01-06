namespace EHRWebApp.DTOs;

// DTO (Data Transfer Object) is a lightweight object
// used to transfer data from the backend to the UI.
// It does NOT represent a database table.
// It exists only to shape data for display or API responses.
public record PendingLabDTO(

    // Holds the full name of the patient (FirstName + LastName).
    // This value is calculated in the LINQ query,
    // not stored directly in the database.
    string PatientName,

    // Stores the type of lab test (e.g., Blood Sugar, Cholesterol).
    // This comes directly from the LabTest table.
    string TestType,

    // Represents the date when the lab test was conducted.
    // Used in the UI to determine whether the lab result is pending.
    DateTime TestDate
);