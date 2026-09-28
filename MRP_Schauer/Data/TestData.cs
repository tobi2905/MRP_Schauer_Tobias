using MRP_Schauer.Model.Enums;
using MRP_Schauer.Model;

namespace MRP_Schauer.Data;

internal class TestData
{
    public List<Media> MediaList { get; set; }
    public List<User> UserList { get; set; }
    public List<Rating> RatingList { get; set; }

    public TestData()
    {
        UserList = new List<User>();
        UserList.Add(new User("Alex", "12345678"));
        UserList.Add(new User("Flo", "12345678"));
        UserList.Add(new User("John", "12345678"));
        UserList.Add(new User("Sarah", "12345678"));
        UserList.Add(new User("Sue", "12345678"));


        MediaList = new List<Media>();
        MediaList.Add(new Movie("Matrix", "Movie about the Matrix", 1999, UserList[0].GetUserId(), Genre.SCIFI, 120));
        MediaList.Add(new Movie("Titanic", "Movie about the Titanic", 1997, UserList[1].GetUserId(), Genre.ROMANCE, 110));
        MediaList.Add(new Movie("Star Wars", "A long time ago in a galaxy far away", 1977, UserList[2].GetUserId(), Genre.SCIFI, 110));
    }
}