using Grpc.Core;
using Student.Protos;

namespace Student.GRPCService
{
    public class StduentGRPCServer : StudentGRPC.StudentGRPCBase
    {
        public StduentGRPCServer()
        {
        }

        public override Task<StudentReply> GetOneStudent(StudentRequest request, ServerCallContext context)
        {
            var response = new StudentReply
            {
                Name = "John Doe Student",
                RollNo = "20ECA48"
            };
            return Task.FromResult(response);
        }
    }
}
