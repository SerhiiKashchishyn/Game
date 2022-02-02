using Game.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.Infrastructure.Repository
{
    public class ShootRepository : IShootRepository
    {
        public void Shoot()
        {
            Console.WriteLine("Entity is  shooting");
        }
    }
}
