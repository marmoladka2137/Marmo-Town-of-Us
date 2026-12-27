using TouMarmo.Modules.TrollLobby;
using static TouMarmo.Modules.TrollLobby.TrollPolicy;
var checks = 0;
void Check(bool ok) { if (!ok) throw new Exception($"Failure at {checks}"); checks++; }
Check(Dispatch(true,null,50)==RoleDispatch.Initial);
Check(Dispatch(true,0,50)==RoleDispatch.Initial);
Check(Dispatch(false,null,50)==RoleDispatch.Initial);
Check(Dispatch(false,50,50)==RoleDispatch.AlreadyApplied);
Check(Dispatch(false,50,0)==RoleDispatch.Replace);
foreach (int n in new[]{1,2,3,5,10,15,16,30})
foreach (int forced in new[]{0,n-1}.Distinct())
foreach (ushort target in new ushort[]{0,1,77,500})
{
    var ids = Enumerable.Range(100,n).ToArray();
    var seats = ids.Select((_,i)=>(ushort)(i==0?1:0)).ToList();
    var pool = ReserveSeats(seats,new[]{(seats[forced],target)});
    var plan = Match(ids,pool,(id,r)=> id!=ids[forced] || r==target,
        id=>id==ids[forced]?target:seats[id-100]);
    Check(plan!=null && plan.Count==n && plan[ids[forced]]==target);
    Check(plan!.Values.Order().SequenceEqual(pool.Order()));
    Check(target<2 || plan.Values.Count(v=>v==target)==1);
}
var policy = new TrollPolicy();
policy.Block("abc","role","77",true);
policy.Roles[100]=77;
policy.EndGame();
Check(policy.Roles.Count==0 && policy.Blocked("xABC","role","77"));
Console.WriteLine($"PASS {checks} Troll Lobby planning and dispatch checks");
