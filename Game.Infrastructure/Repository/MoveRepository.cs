using Game.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Game.Infrastructure.Repository
{
    public class MoveRepository : IMoveRepository
    {
        public void MoveTank()
        {
            Console.WriteLine("Tank is moving");
        }
        public void MovePlane()
        {
            Console.WriteLine("Plane is flying");
        }
    }

}
