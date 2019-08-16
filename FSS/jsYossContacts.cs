using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Diagnostics;
using Windows.ApplicationModel.Contacts;
using Newtonsoft.Json.Linq;

namespace FSS
{
    public struct yossContact
    {
        public string FirstName;
        public string LastName;
        public string Email;
    }

    /**
     *
     * Usage: 
     *  jsYossContacts.bumpContacts(); // Somewhere initisch.
     *  ..
     *  // In a timer, called once or twice a second:
     *  if(jsYossContacts.HasContacts())
     *  {
     *      contacts = jsYossContacts.fetchContacts();
     *      // Done! Now you can loop through all contacts.
     *  }   
     */
    public class jsYossContacts
    {
        protected List<yossContact> contacts = new List<yossContact>();
        protected bool ContactListDone = false;

        public bool hasContacts()
        {
            return ContactListDone;
        }

        public int contactCount()
        {
            if (ContactListDone == false)
                return -1;

            return contacts.Count;
        }

        public string fetchContact(int nr)
        {
            yossContact contact;
            if (ContactListDone && this.contacts.Count > nr)
            {
                contact = this.contacts[nr];
            }
            else
            {
                contact = new yossContact() { FirstName = "", LastName = "", Email = "" };
            }

            // Again, thank you terrifyingthings for great source of previous work. :) 
            JObject obj = JObject.FromObject(contact);
            string res = obj.ToString();
            return res;
        }

        /*public List<yossContact> fetchContacts()
        {
            if (contacts.Count > 0)
                return contacts;

            return null;
        }*/

        public string flomp()
        {
            return "Hamster! " + contacts.Count;
        }

        /*public async void bumpContacts()
        {
            await IterateThroughContactsForContactListId();
            return;

            // Create a task..
            Task<string> contact = contactsAsync();

            // ...then wait for it to complete.
            string name = await contact;

            contactNames.Add(name);
        }*/

        /*private async Task<string> contactsAsync()
        {
            ContactPicker contactPicker = new ContactPicker();

            contactPicker.SelectionMode = ContactSelectionMode.Contacts;

            // Ger null...
            IReadOnlyList<ContactInformation> list = await contactPicker.PickMultipleContactsAsync();

            // Select only this field.
            // contactPicker.DesiredFieldsWithContactFieldType.Add(ContactFieldType.Address);
            Windows.System.User user = contactPicker.User;

            // Kraschar..
            Contact contact = await contactPicker.PickContactAsync();

            string name = contact.DisplayName;

            return name;
        }*/

        // Call this without awaiting it, then poll fetchContacts() until it contains a result.
        // Make sure you only poll once or twice a second.
        // 
        // Since microsoft docs are kinda useless with non-working examples, stackoverflow to the rescue: (also microsofts)
        //https://stackoverflow.com/questions/34647386/windows-phone-10-is-possible-to-edit-add-new-contact-programmatically-in-wind
        public async void bumpContacts()
        {
            ContactStore allAccessStore = await ContactManager.RequestStoreAsync(ContactStoreAccessType.AllContactsReadOnly);

            var contacts = await allAccessStore.FindContactsAsync();
            foreach (var contact in contacts)
            {
                //process aggregated contacts
                if (contact.IsAggregate)
                {
                    //here contact.ContactListId is "" (null....)                  
                    //in this case if you need the the ContactListId then you need to iterate through the raw contacts
                    var rawContacts = await allAccessStore.AggregateContactManager.FindRawContactsAsync(contact);
                    foreach (Contact rawContact in rawContacts)
                    {
                        /*foreach(ContactAddress address in rawContact.Addresses)
                        {
                            //Debug.WriteLine(address);
                        }
                        foreach(ContactEmail email in rawContact.Emails)
                        {
                            //Debug.WriteLine(email);
                        }*/

                        //Here you should have ContactListId
                        //Debug.WriteLine($"aggregated, name: {rawContact.DisplayName }, ContactListId: {rawContact.ContactListId}");

                        AddContact(rawContact);
                    }
                }
                else //not aggregated contacts should work
                {
                    //Debug.WriteLine($"not aggregated, name: {contact.DisplayName }, ContactListId: {contact.ContactListId}");

                    AddContact(contact);
                }
            }

            this.ContactListDone = true;
        }

        // Just transfer the Contact to a yossContact and add it to list contacts.
        private void AddContact(Contact contact)
        {
            string email = "";
            if (contact.Emails.Count > 0)
            {
                ContactEmail ce = contact.Emails.First();
                email = ce.Address;
            }

            yossContact c = new yossContact
            {
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = email
            };

            this.contacts.Add(c);
        }
    }
}
