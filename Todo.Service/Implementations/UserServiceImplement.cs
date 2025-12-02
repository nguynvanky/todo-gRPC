using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User;

namespace Todo.Service.Implementations
{
    public class UserServiceImplement : User.UserService.UserServiceBase
    {
        public override Task<UserResponse> GetFullNameById(UserIdRequest request, ServerCallContext context)
        {
           var fullName = request.UserId switch
            {
                "1" => "John Doe",
                "2" => "Jane Smith",
                "3" => "Alice Johnson",
                _ => "Unknown User"
            };
            var response = new UserResponse
            {
                FullName = fullName
            };
            return Task.FromResult(response);
        }
    }
}
