/************************************************************************** 
 * Author: Will Hughes
 * Date: 10/26/2025
 * SDC320L Week 3 Project
 * 
 * This is the FriendContact class for my Rolodex/Contacts console application.
 * Adds the Nickname and SocialHandle properties to the base Contact Class output.
 * Is derived from the Contact abstract base class utilizing inheritance
 */

namespace RolodexApp
{
        public class FriendContact : Contact
    {
        public string Nickname { get; set; } = string.Empty;
        public string SocialHandle { get; set; } = string.Empty;

        public FriendContact(int id, string first, string last, string phone, string email,
                    string nickname, string socialHandle = "") : base(id, first, last, phone, email)
                {
                    Nickname = nickname ?? string.Empty;
                    SocialHandle = socialHandle ?? string.Empty;
                }

        //Minimal overload
        public FriendContact(string first, string last)
                : base(0, first, last, "", "") { }

        //Copy constructor
        public FriendContact(FriendContact other)
            : this(0, other?.FirstName ?? "", other?.LastName ?? "",
                   other?.Phone ?? "", other?.Email ?? "", other?.Nickname ?? "", other?.SocialHandle ?? ""){ }


        public override string GetCategory() => "Friend";


        protected override string FormatExtras()
        {
            string nick = (string.IsNullOrWhiteSpace(Nickname) ? "" : $" \"{Nickname}\"").PadRight(18);
            string soc = (string.IsNullOrWhiteSpace(SocialHandle) ? "" : $" @{SocialHandle}").PadRight(18);
            return $"{nick} {soc}";
        } 
    }
}