using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyEShop.Models
{
    public class Cart
    {
        public Cart()
        {
            CartItems = new List<CartItem>();
        }
        public int OrderId { get; set; }
        public List<CartItem> CartItems { get; set; }

        public void addItem(CartItem item)
        {
            var cartItem = CartItems.Find(i => i.Item.Id == item.Item.Id);
            if (cartItem != null)
            {
                cartItem.Quantity += 1;
            }
            else
            {
                // اولین باره اضافه میشه
                CartItems.Add(item);
            }
        }

        public void removeItem(int itemId)
        {
            var item = CartItems.SingleOrDefault(i => i.Item.Id == itemId);
            if (item?.Quantity <= 1)
            {
                CartItems.Remove(item);
            }else if (item!=null)
            {
                item.Quantity -= 1;
            }

        }
    }
}
