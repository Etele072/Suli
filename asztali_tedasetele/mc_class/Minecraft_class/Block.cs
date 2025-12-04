using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Minecraft_class
{
    class Block:I_item
    {
        private int id;
        private string name;
        private int stackSize;
        private bool gravity;
        private EBlockType type;

        public bool Gravity
        {
            get
            {
                return gravity;
            }
            set
            {
                gravity = value ? true : false;
            }
        }

        public EBlockType Type
        {
            get
            {
                return type;
            }
            set
            {
                switch (value)
                {
                    case EBlockType.BLOCK:
                        type = value;
                        break;
                    case EBlockType.SLAB:
                        type = value;
                        break;
                    case EBlockType.STAIRS:
                        type = value;
                        break;
                    default:
                        throw new Exception("Nincs ilyen típus");
                }
            }
        }

        public Block(string name, int stack, bool grav, EBlockType type) : base(name, stack)
        {
            base.Id = 1;
            this.Gravity = grav;
            this.Type = type;
        }
    }
}
