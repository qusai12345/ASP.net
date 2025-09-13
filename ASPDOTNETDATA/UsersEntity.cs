using ASPDOTNETCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ASPDOTNETDATA
{
	internal class UsersEntity : IDataHelpper<User>
	{
		List<User> ListOFUsers;
		private User user;
		public UsersEntity()
		{
			ListOFUsers = new List<User>();
		}
		public void Add(User table)
		{
			ListOFUsers.Add(table);
		}

		public void Delete(int Id)
		{
			user = Find(Id);
			ListOFUsers.Remove(user);
		}

		public void Edite(int Id, User table)
		{
			user = Find(Id);
			user = new User {
				FName = table.FName,
				LName = table.LName,
				Email = table.Email,
				Bio = table.Bio,
				Phone = table.Phone,
				Password = table.Password

			};
		}

		public User Find(int Id)
		{
			return ListOFUsers.Where(x=>x.Id == Id).First();
		}

		public List<User> Getdata()
		{
			return ListOFUsers;
		}

		public List<User> Search(string SearchItem)
		{
			return ListOFUsers.Where(x=>x.Id.ToString() == SearchItem
			|| x.FName.Contains(SearchItem)
			|| x.LName.Contains(SearchItem)
			|| x.Email == SearchItem
			|| x.Bio.Contains(SearchItem)
			|| x.Password.ToString().Contains(SearchItem)
			|| x.Phone.ToString() == SearchItem
			).ToList();
		}
	}
}
