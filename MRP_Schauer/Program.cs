using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Data;
using MRP_Schauer.Presentation;
using MRP_Schauer.Presentation.Controllers;

namespace MRP_Schauer
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // data layer
            IUserRepository userRepository = new UserRepository();
            IMediaRepository mediaRepository = new MediaRepository();
            ITokenRepository tokenRepository = new TokenRepository();

            // business layer
            TokenService tokenService = new TokenService(tokenRepository);
            AuthService authService = new AuthService(userRepository, tokenService);
            UserLogic userLogic = new UserLogic(userRepository);
            MediaLogic mediaLogic = new MediaLogic(mediaRepository);

            // presentation layer
            List<Controller> controllers = new List<Controller>
            {
                new MediaController(mediaLogic),
                new UserController(userLogic, authService)
            };

            API api = new API("http://localhost:8080/", authService, controllers);
            api.Start();
        }
    }
}