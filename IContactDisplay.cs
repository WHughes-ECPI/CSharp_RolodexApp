/************************************************************************** 
 * Author: Will Hughes
 * Date: 11/7/2025
 * SDC320L Week 5 Project
 * 
 * This is the Contacts class for my Rolodex/Contacts console application.
 * Sets the base Contact information and display output format.
 * ToDisplayRow formatting will be migrated to the interface in the future.
 */

namespace RolodexApp
{

    //Interface contract for displayable contacts
    public interface IContactDisplay
    {
       string ToDisplayRow();
    }
}