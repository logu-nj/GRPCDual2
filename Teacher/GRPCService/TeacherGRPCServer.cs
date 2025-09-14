using Grpc.Core;
using Teacher.Protos;

namespace Teacher.GRPCService
{
    public class TeacherGRPCServer : StudentGRPC.StudentGRPCBase
    {
        public TeacherGRPCServer()
        {
        }

        public override Task<StudentReply> GetOneStudent(StudentRequest request, ServerCallContext context)
        {
            var response = new StudentReply
            {
                Name = "John Doe Teacher",
                RollNo = "20ECA48"
            };
            return Task.FromResult(response);
        }
    }
}
