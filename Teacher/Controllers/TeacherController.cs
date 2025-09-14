using Microsoft.AspNetCore.Mvc;
using Teacher.Protos;

namespace MyApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeacherController : ControllerBase
{
    private readonly StudentGRPC.StudentGRPCClient _grpcClient;

    public TeacherController(StudentGRPC.StudentGRPCClient grpcClient)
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