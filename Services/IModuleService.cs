using System.Collections.Generic;
using System.Threading.Tasks;
using Neo.DTO;
using Neo.Models;

namespace Neo.BLL
{
    public interface IModuleService
    {
        Task<Module> AddModuleAsync(int courseId, CreateModuleDto dto);
        Task<IEnumerable<Module>> GetModulesAsync(int courseId);
        Task<Module> UpdateModuleAsync(int moduleId, UpdateModuleDto dto);
        Task<bool> DeleteModuleAsync(int moduleId);
    }
}
