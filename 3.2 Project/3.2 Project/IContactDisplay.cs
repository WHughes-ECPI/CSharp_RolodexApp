/************************************************************************** 
 * Author: Will Hughes
 * Date: 10/26/2025
 * SDC320L Week 3 Project
 * 
 * This is the Contacts class for my Rolodex/Contacts console application.
 * Sets the base Contact information and display output format
 */

namespace RolodexApp
{

    //Interface contract for displayable contacts
    public interface IContactDisplay
    {
        string ToDisplayRow();
        string GetCategory();
    }
}