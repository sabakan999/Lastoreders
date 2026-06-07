using UnityEngine;
using System;

[System.Serializable]
public class ProductData
{
    public string productName;
    public Sprite productImage;
    public int price;

    [TextArea(2, 4)] public string descriptionShort;
    [TextArea(2, 6)] public string descriptionLong;

    public Sprite subImage1;
    [TextArea(2, 4)] public string descriptionExtra;
    public Sprite subImage2;

    public bool hasVideo;
    [TextArea(1, 3)] public string caution;

    //不気味商品かどうか
    public bool isCreepyProduct;

    //目的商品かどうか
    public bool isTargetProduct;
}
