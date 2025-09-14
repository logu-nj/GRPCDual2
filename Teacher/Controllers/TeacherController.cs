using Microsoft.AspNetCore.Mvc;
using Teacher.Protos; // from proto

namespace Teacher.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly StudentGRPC.StudentGRPCClient _studentClient;

        // ✅ Inject the generated gRPC client directly
        public TeacherController(StudentGRPC.StudentGRPCClient studentClient)
        {
            _studentClient = studentClient;
        }

        [HttpGet]
        public async Task<StudentReply> Get()
        {
            return await _studentClient.GetOneStudentAsync(new StudentRequest { RollNo = "1" });
        }
    }
}