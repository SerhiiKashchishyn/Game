using Game.Infrastructure.Repository;
using Game.RepositoryInterfaces;
var a = new MoveRepository();
var b = new ShootRepository();
//Tank warTank = new Tank(a, b);
Tank warTank = new Tank(new MoveRepository(), new ShootRepository());
Plane warPlane = new Plane(a, b);
Tank engTank = new Tank(a);
Plane engPlane = new Plane(a);
Tower tower = new Tower(b);
public class Tank
{
    private readonly IMoveRepository _moveRepository;
    private readonly  IShootRepository _shootRepository;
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
public class Tower
{
    private readonly IShootRepository _shootRepository;
    public Tower(IShootRepository shootRepository)
    {
        _shootRepository = shootRepository;
        _shootRepository.Shoot();
    }   
}

