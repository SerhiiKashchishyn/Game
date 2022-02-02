using Game.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    public class Plane
    {
        private readonly IMoveRepository _moveRepository;
        private readonly IShootRepository _shootRepository;
        public Plane(IMoveRepository moveRepository, IShootRepository shootRepository)
        {
            _moveRepository = moveRepository;
            _shootRepository = shootRepository;
            _moveRepository.MovePlane();
            _shootRepository.Shoot();
        }
        public Plane(IMoveRepository moveRepository)
        {
            _moveRepository = moveRepository;
            _moveRepository.MovePlane();
        }
    }
}
