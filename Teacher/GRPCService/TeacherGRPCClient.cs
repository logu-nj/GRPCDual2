using Grpc.Core;
using Teacher.Protos;
namespace Teacher.GRPCService
{
    public class TeacherGRPCClient
    {
        public StudentGRPC.StudentGRPCClient obj;
        public TeacherGRPCClient()
        {
            // Connect to server (plaintext, port 5000)
            var channel = new Channel("localhost:5000", ChannelCredentials.Insecure);
            obj = new StudentGRPC.StudentGRPCClient(channel);
        }

        
    }
}
