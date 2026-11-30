using WebApiApplication.Models;
using static WebApiTest.Helper;

namespace WebApiTest.Controllers;

[TestClass]
public class UsersControllerCookieTest
{
    private readonly Guid testGuid = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa4");

    [TestMethod]
    public async Task Test1_Add()
    {
        var client = await Login(auth: EnAuth.None);
        var result = await Requests.AddUser(client, new UserWithPassword() { Id = testGuid, Login = "test1", Password = "test1" }, CancellationToken.None);
        Assert.IsTrue(result);
    }

    [TestMethod]
    [DependsOn(nameof(Test1_Add))]
    public async Task Test2_Get()
    {
        var client = await Login(auth: EnAuth.Cookie);
        var users = await Requests.GetUsers(client, new Filter(), CancellationToken.None);
        Assert.IsTrue(users?.Length > 0);
    }

    [TestMethod]
    [DependsOn(nameof(Test2_Get))]
    public async Task Test3_Search()
    {
        var client = await Login(auth: EnAuth.Cookie);
        var users = await Requests.GetUsers(client, new Filter() { Search = "te" }, CancellationToken.None);
        Assert.IsTrue(users?.Length > 0);
    }

    [TestMethod]
    [DependsOn(nameof(Test3_Search))]
    public async Task Test4_Update()
    {
        var client = await Login(auth: EnAuth.Cookie);
        var user = await Requests.GetUser(client, testGuid, CancellationToken.None);
        Assert.IsNotNull(user);
        var result = await Requests.UpdateUser(client, new UserWithPassword() { Id = user.Id, Login = user.Login, Password = "123" }, CancellationToken.None);
        Assert.IsTrue(result);
    }

    [TestMethod]
    [DependsOn(nameof(Test4_Update))]
    public async Task Test5_Delete()
    {
        var client = await Login(auth: EnAuth.Cookie);
        var user = await Requests.GetUser(client, testGuid, CancellationToken.None);
        Assert.IsNotNull(user);
        var result = await Requests.DeleteUser(client, user.Id, CancellationToken.None);
        Assert.IsTrue(result);
    }
}
