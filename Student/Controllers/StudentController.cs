using Microsoft.AspNetCore.Mvc;
using Student.Protos;

namespace MyApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly StudentGRPC.StudentGRPCClient _grpcClient;

    public StudentController(StudentGRPC.StudentGRPCClient grpcClient)
    {
        _grpcClient = grpcClient;
    }

    [HttpGet("{rollNo}")]
    public async Task<StudentReply> GetStudent(string rollNo)
    {
        var response = await _grpcClient.GetOneStudentAsync(new StudentRequest { RollNo = rollNo });
        return response;
    }
}