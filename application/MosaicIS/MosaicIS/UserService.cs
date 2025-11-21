using MosaicIS.Core.DAL.Repositories;
using MosaicIS.Core.Models;
using System.Collections.Generic;

namespace MosaicIS.Core.BLL.Services
{
    public class UserService
    {
        private UserRepository _userRepository;

        public UserService()
        {
            _userRepository = new UserRepository();
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }
    }
}