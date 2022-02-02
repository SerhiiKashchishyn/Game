using Game.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    public class Tank
    {
        private readonly IMoveRepository _moveRepository;
        private readonly IShootRepository _shootRepository;
        public Tank(IMoveRepository moveRepository, IShootRepository shootRepository)
        {
            _moveRepository = moveRepository;
            _shootRepository = shootRepository;
            _moveRepository.MoveTank();
            _shootRepository.Shoot();
        }
        public Tank(IMoveRepository moveRepository)
        {
            _moveRepository = moveRepository;
            _moveRepository.MoveTank();
        }
    }
}
