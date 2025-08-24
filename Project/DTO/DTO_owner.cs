using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class Owner
    {
        private string _idOwner;
        private string _name;
        private string _phone;
        private string _address;
        private string _email;

        public string IdCustomer
        {
            get { return _idOwner; }
            set { _idOwner = value; }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public Owner() { }
        public Owner(string idOwner, string name, string phone, string address, string email)
        => (_idOwner, _name, _phone, _address, _email) = (idOwner, name, phone, address, email);
    }
}
