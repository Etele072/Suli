using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Minecraft_class
{
    
    class I_item
    {

        #region mezők
        static int ID;
        private int id;
        private string name;
        private int stackSize;
        //private byte minStack = 1;
        private byte maxStack = 64;
        #endregion

        #region propertyk
        public int Id
        {
            get
            {
                return id;
            }
            set
            {
                id = ID++;
            }
        }
        public string Name 
        {
            get 
            {
                return name;
            }
            set
            {
                if (value == null)
                {
                    throw new Exception("A név nem lehet null!");
                } 
                else if (value == "")
                {
                    throw new Exception("A név nem lehet null!");
                }
                else if (value.Length < 3)
                {
                    throw new Exception("A név nem lehet 3 karakternél rövidebb");
                }
                else
                {
                    name = value;
                }
            } 
        }
        public int StackSize 
        {
            get
            {
                return stackSize;
            }
            set
            {
                if (value < 1)
                {
                    throw new Exception("Nem lehet egynél kisebb a srack mérete");
                }
                else if(value > maxStack)
                {
                    throw new Exception("Nem lehet a maxStack-nél nagyobb a srack mérete");
                }
                else
                {
                    stackSize = value;
                }
            }

        }
        public int GetID()
        {
            return ID;
        }
        #endregion

        #region Konstruktorok
        public i_item()
        {
            throw new Exception("Nem lehet mezők nélkül példány tlétrehozni");
        }
        public i_item(string In_name,int In_Stack)
        {
            this.Id = ID++;
            this.Name = In_name;
            this.StackSize = In_Stack;
        }

        public override string ToString()
        {
            return ("Item: {0} - {1} ({2})", Id, name, stackSize).ToString();
        }
        #endregion
    }
}
