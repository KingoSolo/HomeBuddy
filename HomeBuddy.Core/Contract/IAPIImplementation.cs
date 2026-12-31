using HomeBuddy.Core.DTO.Request;
using HomeBuddy.Core.DTO.Response;
using System.Threading.Tasks;

namespace HomeBuddy.Core.Contract
{
    public interface IAPIImplementation
    {
        Task<SendMailResponse> SendMail(SendMailRequest request);
    }
}
