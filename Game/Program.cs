using Game;
using Game.Infrastructure.Repository;
var a = new MoveRepository();
var b = new ShootRepository();
Tank warTank = new Tank(a,b);
Plane warPlane = new Plane(a, b);
Tank engTank = new Tank(a);
Plane engPlane = new Plane(a);
Tower tower = new Tower(b);

    


