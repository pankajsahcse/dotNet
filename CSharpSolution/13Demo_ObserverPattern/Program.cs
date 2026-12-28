namespace _13Demo_ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var channel = new YouTubeChannel("NYC RAAZ");

            var john = new Subscriber("John");
            var alice = new Subscriber("Alice");
            var david = new Subscriber("David");

            // Event Coupling with the Delegates (Method References)
            channel.NewVideoUploaded += john.ReceiveNotifications;
            channel.NewVideoUploaded += alice.ReceiveNotifications;
            channel.NewVideoUploaded += david.ReceiveNotifications;

            channel.UploadVideo("About Observer Design Pattern");

            Console.WriteLine("\n--------------------------\n");

            channel.NewVideoUploaded -= david.ReceiveNotifications;

            Console.WriteLine("David has Unsubscribe the Youtube Channel");

            var tom = new Subscriber("Tom");

            channel.NewVideoUploaded += tom.ReceiveNotifications;
            channel.NewVideoUploaded += alice.ReceiveNotifications;

            channel.UploadVideo("New Video for Observer Design Pattern");

        }
    }

    public class YouTubeChannel
    {
        // Delegate
        public delegate void VideoUploadedHandler(string videoTitle);
        // Event
        public event VideoUploadedHandler NewVideoUploaded;
        private string _ChannelName;
        public YouTubeChannel(string name)
        {
            _ChannelName = name;
        }


        public void UploadVideo(string videoTitle)
        {
            Console.WriteLine($"\n{_ChannelName} uploaded a new video: {videoTitle}");
            // I can raise an event

            NewVideoUploaded?.Invoke(videoTitle);
        }

    }

    // Observer
    public class Subscriber
    {
        private string _SubscriberName;
        public Subscriber(string name)
        {
            _SubscriberName = name;
        }

        public void ReceiveNotifications(string videoTitle)
        {

            // notifications can be sent vis mobile app, or web app
            Console.WriteLine($"{_SubscriberName}: you have received notification: New video uploaded - {videoTitle}");
        }

    }
}
