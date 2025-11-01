/************************************************************************** 
 * Author: Will Hughes
 * Date: 11/1/2025
 * SDC320L Week 4 Project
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