using System;
using System.Collections.Generic;
using System.Text;

namespace ASPDOTNETDATA
{
	public interface IDataHelpper<Table>
	{
		List<Table> Getdata();
		List<Table> Search(String SearchItem);
		Table Find(int Id);

		void Add(Table table);
		void Edite(int Id,Table table);
		void Delete(int Id);
		
	}
}
