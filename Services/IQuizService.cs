using System.Threading.Tasks;
using Neo.DTO;
using Neo.Models;

namespace Neo.BLL
{
    public interface IQuizService
    {
        Task<Quiz> CreateQuizAsync(int lessonId, CreateQuizDto dto);
        Task<Quiz> GetQuizAsync(int quizId);
        Task<object> SubmitQuizAsync(int quizId, SubmitQuizDto dto);
        Task<object> GetQuizResultsAsync(int quizId);
    }
}
