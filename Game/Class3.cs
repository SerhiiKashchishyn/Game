using Game.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    public class Tower
    {
        private readonly IShootRepository _shootRepository;
        public Tower(IShootRepository shootRepository)
        {
            _shootRepository = shootRepository;
            _shootRepository.Shoot();
        }
    }
}
