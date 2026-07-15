using FreeApi.Models;
using FreeApi.Dtos;

namespace FreeApi.Services;


public class UserService
{
    public List<Users> Userlist = new List<Users>();

    public List<Users> GetUsers()
    {
        return Userlist;
    }

    public string createUser(createuserdto userdto)
    {
        Users user = new Users();
        
        user.email = userdto.email;
        user.password = userdto.password;
        user.name = userdto.name;
        
        Userlist.Add(user);
        return "user created";
    }


}