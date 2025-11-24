
using Terraria.ModLoader;
using Terraria;
using Terraria.ID;
using Terraria.Audio;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ModLoader.Config;
using System.ComponentModel;

namespace SellTrashedItems
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class SellTrashedItems : Mod
	{
        public static bool showPriceInTooltip = true;
        public static float priceMult = 1f;
    }

    public class TrashPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            if (Player.trashItem != null && Player.trashItem.TryGetGlobalItem(out TrashItem tItem))
            {
                if (!tItem.givenMoney && !Player.trashItem.IsCurrency)
                {
                    tItem.givenMoney = true;

                    int ogValue = Player.trashItem.value;
                    Player.trashItem.value = (int)(Player.trashItem.value * SellTrashedItems.priceMult);
                    Player.SellItem(Player.trashItem);
                    Player.trashItem.value = ogValue;

                    if (Player.trashItem.value > 0)
                    {
                        SoundEngine.PlaySound(SoundID.Coins);
                    }
                }
            }

            for (int i = 0; i < 50; i++)
            {
                if (Player.inventory[i] != null)
                {
                    BuyIfSold(Player.inventory[i]);
                }
            }

            if (Main.mouseItem != null && Main.mouseItem.TryGetGlobalItem(out TrashItem tItem2))
            {
                BuyIfSold(Main.mouseItem);
            }
        }

        public void BuyIfSold(Item item)
        {
            if (item.TryGetGlobalItem(out TrashItem tItem))
            {
                if (tItem.givenMoney)
                {
                    tItem.givenMoney = false;
                    
                    if (!Player.BuyItem((int)(item.value / 5f * item.stack * SellTrashedItems.priceMult)))
                    {
                        bool overFlowing;
                        long num = Utils.CoinsCount(out overFlowing, Player.inventory, 58, 57, 56, 55, 54);
                        long num2 = Utils.CoinsCount(out overFlowing, Player.bank.item);
                        long num3 = Utils.CoinsCount(out overFlowing, Player.bank2.item);
                        long num4 = Utils.CoinsCount(out overFlowing, Player.bank3.item);
                        long num5 = Utils.CoinsCount(out overFlowing, Player.bank4.item);
                        Player.PayCurrency(Utils.CoinsCombineStacks(out overFlowing, num, num2, num3, num4, num5));
                    }

                    if (item.value > 0)
                    {
                        SoundEngine.PlaySound(SoundID.Coins);
                    }
                }
            }
        }
    }

    public class TrashItem : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public bool givenMoney = false;

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!SellTrashedItems.showPriceInTooltip)
            {
                return;
            }

            if (!tooltips.Exists(x => x.Name == "Trash Price") && item.value > 0)
            {
                int[] value = Utils.CoinsSplit((int)(item.value * item.stack / 5f * SellTrashedItems.priceMult));

                string text = "";
                Color? color = null;

                if (value[3] > 0)
                {
                    text += value[3] + " platinum ";
                    if (color == null) color = new Color(220, 220, 198);
                }

                if (value[2] > 0)
                {
                    text += value[2] + " gold ";
                    if (color == null) color = new Color(224, 201, 92);
                }

                if (value[1] > 0)
                {
                    text += value[1] + " silver ";
                    if (color == null) color = new Color(181, 192, 193);
                }

                if (value[0] > 0)
                {
                    text += value[0] + " copper ";
                    if (color == null) color = new Color(246, 138, 96);
                }
                

                tooltips.Add(new TooltipLine(Mod, "Price", "Trash price: " + text)
                {
                    OverrideColor = color == null ? Color.Silver : color,
                });
            }
        }
    }

    public class Config : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [Header($"ConfigHeader")]

        [DefaultValue(true)]
        public bool showPriceInTooltip = true;

        [DefaultValue(1f)]
        [Slider()]
        [Increment(0.1f)]
        [Range(0f, 1f)]
        public float priceMultiplier = 1f;

        public override void OnChanged()
        {
            SellTrashedItems.showPriceInTooltip = showPriceInTooltip;
            SellTrashedItems.priceMult = priceMultiplier;
        }
    }
}
