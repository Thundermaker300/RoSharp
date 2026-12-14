using Newtonsoft.Json.Linq;
using RoSharp.Enums;
using RoSharp.Http;
using RoSharp.Structures;

namespace RoSharp.API.Assets.Experiences
{
    /// <summary>
    /// Represents a live game server.
    /// </summary>
    public class GameServer
    {
        internal Place place { get; init; }

        /// <summary>
        /// Gets the <see cref="Experiences.Place"/> this server is connected to.
        /// </summary>
        public Place Place => place;

        /// <summary>
        /// The unique Id of the server.
        /// </summary>
        public string ServerId { get; init; }

        /// <summary>
        /// The current amount of players playing on this server.
        /// </summary>
        public int Playing { get; init; }

        /// <summary>
        /// The maximum amount of players that can be in this server concurrently.
        /// </summary>
        public int MaxPlayers { get; init; }

        /// <summary>
        /// The average ping from all users within the place server.
        /// </summary>
        public int AveragePing { get; init; }

        /// <summary>
        /// The average FPS from all users within the place server.
        /// </summary>
        public double AverageFps { get; init; }

        /// <summary>
        /// Gets a URL that can be used to directly join this server.
        /// </summary>
        public string JoinUrl => $"https://www.roblox.com/games/{place.Id}/game?placeId={place.Id}&jobId={ServerId}";

        // JOB SCRIPT API

        /// <summary>
        /// Gets the IP of the physical server.
        /// </summary>
        public string ServerIp { get; private set; }

        /// <summary>
        /// Gets the Port being used on the physical server for this game server.
        /// </summary>
        public ushort ServerPort { get; private set; }

        /// <summary>
        /// Gets the data center ID of the server.
        /// </summary>
        public int DataCenterId { get; private set; }

        /// <summary>
        /// Gets the country location of the server.
        /// </summary>
        public string ServerCountry { get; private set; }

        /// <summary>
        /// Gets the version of the place this server is running on.
        /// </summary>
        public int PlaceVersion { get; private set; }

        /// <summary>
        /// Gets how long of a queue this server has.
        /// </summary>
        public int Queue { get; private set; }

        /// <summary>
        /// Shuts down this server.
        /// </summary>
        /// <returns>A task that completes when the operation is finished.</returns>
        public async Task<HttpResult> ShutdownAsync()
        {
            HttpMessage message = new(HttpMethod.Post, $"/matchmaking-api/v1/game-instances/shutdown", new
            {
                placeId = place.Id,
                gameId = ServerId,
            })
            {
                AuthType = AuthType.RobloSecurity,
                ApiName = nameof(ShutdownAsync),
            };

            return new(await place.SendAsync(message, Constants.URL("apis")));
        }

        internal async Task GetJoinScriptData()
        {
            HttpMessage message = new(HttpMethod.Post, $"/v1/join-game-instance", new
            {
                placeId = place.Id,
                gameId = ServerId,
            })
            {
                AuthType = AuthType.RobloSecurity,
                ApiName = nameof(GetJoinScriptData),
            };

            var response = await place.SendAsync(message, Constants.URL("gamejoin"));
            dynamic data = JObject.Parse(await response.Content.ReadAsStringAsync());

            ServerIp = data.joinScript.MachineAddress;
            ServerPort = Convert.ToUInt16(data.joinScript.ServerPort);
            DataCenterId = Convert.ToInt32(data.joinScript.DataCenterId);
            ServerCountry = data.joinScript.CountryCode;
            PlaceVersion = Convert.ToInt32(data.joinScript.PlaceVersion);
            Queue = Convert.ToInt32(data.queuePosition);
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"GameServer {ServerId} {{PLACE:{place.Id}}} [{Playing}/{MaxPlayers}] [PING: {AveragePing}] [FPS: {AverageFps}]";
        }
    }
}
