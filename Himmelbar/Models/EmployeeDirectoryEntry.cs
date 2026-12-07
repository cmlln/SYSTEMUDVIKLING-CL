namespace Himmelbar.Models;

//Object til at repræsentere en entry i employee directory, med employeeId, name og username
public sealed record EmployeeDirectoryEntry(int EmployeeId, string Name, string Username);
