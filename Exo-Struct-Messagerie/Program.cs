namespace Exo_Struct_Messagerie
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Message> conversation = new List<Message>();
            string reponse;
            do
            {
                Console.Clear();
                if (conversation.Count == 0)
                {
                    Console.WriteLine("Pas de message.");
                }
                else
                {
                    foreach (Message msg in conversation)
                    {
                        Console.WriteLine($"({msg.dateEnvoie.ToString("HH:mm")}) @{msg.expediteur} :\n{msg.contenu}");
                    }
                }

                Console.WriteLine("Ecrire un nouveau message ? (O)ui - (N)on");
                reponse = Console.ReadLine()!;
                if (reponse.ToUpper() == "O")
                {
                    Message nouveauMsg;
                    Console.WriteLine("Qui est l'expéditeur ?");
                    nouveauMsg.expediteur = Console.ReadLine()!;
                    Console.WriteLine("Quel est le contenu du message ?");
                    nouveauMsg.contenu = Console.ReadLine()!;
                    nouveauMsg.dateEnvoie = DateTime.Now;
                    conversation.Add(nouveauMsg);
                } 
            } while (reponse.ToUpper() == "O");
        }
    }
}
