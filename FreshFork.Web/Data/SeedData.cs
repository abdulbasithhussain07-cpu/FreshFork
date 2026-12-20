using FreshFork.Web.Models;

namespace FreshFork.Web.Data;

public record FoodSeed(
    string Name,
    string CategorySlug,
    string Description,
    decimal Price,
    bool IsVeg,
    bool IsPopular,
    bool IsSpecial);

public static class SeedData
{
    public record CategorySeed(string Name, string Slug, string Description, string Icon, string ImageFile);

    public static readonly CategorySeed[] Categories =
    {
        new("South Indian", "south-indian", "Authentic tiffins and dosas from South India, steamed, crisp and flavourful.", "bi-flower1", "masala-dosa.jpg"),
        new("North Indian", "north-indian", "Rich curries, breads and biryanis from the heart of North India.", "bi-fire", "butter-chicken.jpg"),
        new("Chinese", "chinese", "Indo-Chinese favourites — wok-tossed rice, noodles and starters.", "bi-lightning-charge", "chilli-chicken.jpg"),
        new("Biriyani", "biriyani", "Fragrant dum biryanis slow-cooked with saffron and spices.", "bi-cup-hot", "chicken-biriyani.jpg"),
        new("Fast Food", "fast-food", "Burgers, pizzas, shawarma and more for quick cravings.", "bi-lightning", "chicken-burger.jpg"),
        new("Snacks", "snacks", "Evening snacks and bite-sized favourites.", "bi-cookie", "samosa.png"),
        new("Desserts", "desserts", "Sweet endings — classics and cold desserts.", "bi-cake2", "gulab-jamun.png"),
        new("Drinks", "drinks", "Juices, milkshakes, cold coffee and refreshers.", "bi-cup-straw", "cold-coffee.png"),
    };

    public static readonly FoodSeed[] Foods =
    {
        // ---------- South Indian ----------
        new("Idli", "south-indian", "Soft, spongy steamed rice cakes served with sambar and chutney.", 40m, true, false, false),
        new("Ghee Idli", "south-indian", "Steamed idlis drizzled with generous nutty ghee.", 60m, true, false, false),
        new("Plain Dosa", "south-indian", "Classic crispy rice crepe served with sambar and chutneys.", 50m, true, false, false),
        new("Masala Dosa", "south-indian", "Golden crisp dosa stuffed with spiced potato masala.", 80m, true, true, false),
        new("Ghee Roast", "south-indian", "Extra-crisp roasted dosa drenched in ghee, a Mangaluru classic.", 110m, true, true, true),
        new("Onion Dosa", "south-indian", "Dosa spiced with finely chopped onions, curry leaves and chillies.", 70m, true, false, false),
        new("Podi Dosa", "south-indian", "Rustic dosa coated with spicy idli podi and ghee.", 75m, true, false, false),
        new("Rava Dosa", "south-indian", "Lacy semolina dosa with crisp edges and onion chilli specks.", 90m, true, false, false),
        new("Pongal", "south-indian", "Comforting rice and moong dal cooked with pepper, ginger and ghee.", 60m, true, false, false),
        new("Poori Masala", "south-indian", "Puffed pooris with spicy potato-onion gravy.", 85m, true, false, false),
        new("Vada", "south-indian", "Crispy golden lentil doughnuts, fluffy inside.", 40m, true, false, false),
        new("Sambar Vada", "south-indian", "Soft vada soaked in hot, flavourful sambar.", 50m, true, false, false),
        new("Uttapam", "south-indian", "Thick pancake topped with onions, tomatoes and green chillies.", 80m, true, false, false),
        new("Mini Tiffin", "south-indian", "A delightful platter of assorted tiffins to try everything.", 120m, true, true, false),
        new("Parrota", "south-indian", "Flaky, layered Kerala parotta served with chicken or veg curry.", 40m, true, false, false),
        new("Kothu Parrota", "south-indian", "Shredded parotta stir-fried with spices, eggs and your choice of masala.", 140m, false, true, false),

        // ---------- North Indian ----------
        new("Chapati", "north-indian", "Soft whole-wheat flatbread fresh off the tawa.", 15m, true, false, false),
        new("Butter Naan", "north-indian", "Fluffy tandoor-baked naan brushed with butter.", 60m, true, false, false),
        new("Garlic Naan", "north-indian", "Naan topped with garlic and coriander from the tandoor.", 70m, true, false, false),
        new("Paneer Butter Masala", "north-indian", "Cottage cheese cubes in a rich, creamy tomato-butter gravy.", 220m, true, false, true),
        new("Butter Chicken", "north-indian", "Tandoori chicken simmered in a silky makhani gravy.", 280m, false, true, true),
        new("Dal Tadka", "north-indian", "Yellow lentils finished with a smoky ghee tempering.", 160m, true, false, false),
        new("Palak Paneer", "north-indian", "Cottage cheese in a creamy spiced spinach gravy.", 200m, true, false, false),
        new("Chole Bhature", "north-indian", "Spicy chickpea curry with fluffy fried bhature.", 120m, true, true, false),

        // ---------- Chinese ----------
        new("Veg Fried Rice", "chinese", "Classic Indo-Chinese rice tossed with vegetables and spring onion.", 130m, true, true, false),
        new("Chicken Fried Rice", "chinese", "Wok-fried rice with shredded chicken and vegetables.", 160m, false, false, false),
        new("Schezwan Fried Rice", "chinese", "Spicy fiery rice with house-made schezwan sauce.", 170m, true, false, false),
        new("Veg Noodles", "chinese", "HK-style noodles tossed with crunchy vegetables.", 120m, true, false, false),
        new("Chicken Noodles", "chinese", "Noodles wok-tossed with chicken and greens.", 150m, false, false, false),
        new("Gobi Manchurian", "chinese", "Crispy cauliflower florets in tangy Manchurian sauce.", 140m, true, false, false),
        new("Paneer Manchurian", "chinese", "Fried paneer cubes tossed in spicy Manchurian gravy.", 180m, true, false, false),
        new("Chilli Chicken", "chinese", "Crispy chicken tossed with peppers in fiery chilli sauce.", 200m, false, true, true),
        new("Spring Rolls", "chinese", "Crispy rolls stuffed with seasoned vegetables, served with schezwan dip.", 120m, true, false, false),

        // ---------- Biriyani ----------
        new("Chicken Biriyani", "biriyani", "Classic dum biriyani with tender chicken and saffron rice.", 240m, false, true, false),
        new("Mutton Biriyani", "biriyani", "Slow-cooked mutton layered with fragrant basmati rice.", 300m, false, true, false),
        new("Egg Biriyani", "biriyani", "Spiced biriyani with masala-coated boiled eggs.", 180m, false, false, false),
        new("Veg Biriyani", "biriyani", "Garden vegetables and mint layered in aromatic rice.", 170m, true, false, false),
        new("Hyderabadi Biriyani", "biriyani", "Authentic kacchi dum biriyani with mirchi ka salan.", 280m, false, true, true),
        new("Chicken 65 Biriyani", "biriyani", "Biriyani topped with fiery Chicken 65.", 260m, false, false, false),
        new("Chicken Mandi", "biriyani", "Smoky grilled chicken served over fragrant mandi rice with salad and sauce.", 280m, false, false, false),
        new("Mutton Mandi", "biriyani", "Tender slow-cooked mutton served over fragrant mandi rice with salad.", 340m, false, false, false),

        // ---------- Fast Food ----------
        new("Chicken Burger", "fast-food", "Grilled chicken patty with crisp lettuce and creamy mayo.", 140m, false, true, false),
        new("Veg Burger", "fast-food", "Crispy veggie patty with fresh veggies and house sauce.", 90m, true, false, false),
        new("Cheese Burger", "fast-food", "Juicy patty loaded with melted cheese.", 120m, false, false, false),
        new("Chicken Pizza", "fast-food", "Stone-baked pizza with spiced chicken and mozzarella.", 280m, false, false, false),
        new("Veg Pizza", "fast-food", "Garden fresh vegetables on a cheesy stone-baked base.", 220m, true, false, false),
        new("French Fries", "fast-food", "Golden crispy fries dusted with our signature masala salt.", 90m, true, false, false),
        new("Sandwich", "fast-food", "Grilled club sandwich with cheese, veggies and chutneys.", 100m, true, false, false),
        new("Shawarma", "fast-food", "Juicy chicken shawarma rolled in Lebanese bread with garlic sauce.", 120m, false, true, false),
        new("Grilled Chicken", "fast-food", "Char-grilled half chicken with herb butter.", 260m, false, false, false),
        new("Chicken Nuggets", "fast-food", "Crispy boneless chicken bites with dipping sauce.", 180m, false, false, false),

        // ---------- Snacks ----------
        new("Samosa", "snacks", "Crispy pastry pocket stuffed with spiced potatoes and peas.", 30m, true, true, false),
        new("Puffs", "snacks", "Flaky puffs stuffed with masala vegetables or chicken.", 50m, true, false, false),
        new("Chicken 65", "snacks", "Fiery deep-fried chicken tossed with curry leaves.", 200m, false, true, false),
        new("Chicken Lollipop", "snacks", "Frenched chicken wings, crispy and sassy.", 220m, false, false, false),
        new("Onion Pakoda", "snacks", "Monsoon favourite — crisp onion fritters with spice.", 60m, true, false, false),
        new("Bajji", "snacks", "Gram flour batter fritters with onion, chilli or paneer.", 70m, true, false, false),
        new("Popcorn", "snacks", "Light, airy popcorn — salted or cheesy.", 80m, true, false, false),

        // ---------- Desserts ----------
        new("Gulab Jamun", "desserts", "Warm khoya dumplings soaked in rose-cardamom syrup.", 80m, true, true, false),
        new("Ice Cream", "desserts", "Creamy artisanal ice cream — ask for today's flavours.", 90m, true, false, false),
        new("Brownie", "desserts", "Fudgy chocolate brownie with a crackly top.", 120m, true, false, false),
        new("Chocolate Cake", "desserts", "Layers of moist chocolate sponge and ganache.", 160m, true, false, false),
        new("Falooda", "desserts", "Kulfi, vermicelli, basil seeds and rose syrup sundae.", 120m, true, false, false),
        new("Fruit Salad", "desserts", "Seasonal fresh fruits with honey and mint.", 100m, true, false, false),
        new("Kulfi", "desserts", "Dense, creamy traditional Indian ice cream with pistachio.", 70m, true, false, true),

        // ---------- Drinks ----------
        new("Fresh Lime Juice", "drinks", "Hand-squeezed lime with a hint of salt or sugar.", 60m, true, false, false),
        new("Orange Juice", "drinks", "Freshly squeezed oranges, no added sugar.", 80m, true, false, false),
        new("Apple Juice", "drinks", "Crisp apple juice straight from the fruit.", 90m, true, false, false),
        new("Mango Juice", "drinks", "Thick, sweet mango juice made with alphonso pulp.", 90m, true, true, false),
        new("Badam Milk", "drinks", "Chilled milk infused with almonds and saffron.", 70m, true, false, false),
        new("Rose Milk", "drinks", "Nostalgic pink rose-flavoured chilled milk.", 60m, true, false, false),
        new("Cold Coffee", "drinks", "Blended coffee with ice cream and chocolate.", 110m, true, true, false),
        new("Milkshake", "drinks", "Thick shakes in vanilla, strawberry or chocolate.", 120m, true, false, false),
        new("Soft Drinks", "drinks", "Chilled fizzy drinks — choose your flavour.", 50m, true, false, false),
        new("Water Bottle", "drinks", "Sealed 1 litre bottled drinking water.", 20m, true, false, false),
        new("Tea", "drinks", "Freshly brewed Indian tea with milk and warming spices.", 30m, true, false, false),
    };

    /// <summary>Wikimedia Commons search terms used to fetch a matching photo per item.</summary>
    public static string ImageSearchQuery(string foodName, string categorySlug) => foodName.ToLowerInvariant() switch
    {
        "idli" => "idli",
        "ghee idli" => "ghee idli",
        "plain dosa" => "dosa",
        "masala dosa" => "masala dosa",
        "ghee roast" => "masala dosa",
        "onion dosa" => "onion dosa",
        "podi dosa" or "podidosa" => "podi dosa",
        "rava dosa" => "rava dosa",
        "pongal" => "pongal",
        "poori masala" => "poori masala",
        "vada" => "medu vada",
        "sambar vada" => "medu vada",
        "uttapam" => "uttapam",
        "mini tiffin" => "south indian breakfast",
        "chapati" => "chapta",
        "butter naan" => "naan",
        "garlic naan" => "naan",
        "paneer butter masala" => "paneer butter masala",
        "butter chicken" => "butter chicken",
        "veg fried rice" => "vegetable fried rice",
        "dal tadka" => "dal tadka",
        "palak paneer" => "palak paneer",
        "chole bhature" => "chole bhature",
        "vegetable biryani" => "vegetable biryani",
        "chicken fried rice" => "chicken fried rice",
        "schezwan fried rice" => "chow mein",
        "veg noodles" => "hakka noodles",
        "chicken noodles" => "hakka noodles",
        "gobi manchurian" => "gobi manchurian",
        "paneer manchurian" => "manchurian",
        "chilli chicken" => "chilli chicken",
        "spring rolls" => "spring roll",
        "chicken biriyani" or "chicken biryani" => "biryani",
        "mutton biriyani" or "mutton biryani" => "mutton biryani",
        "egg biriyani" or "egg biryani" => "egg biryani",
        "veg biriyani" or "veg biryani" => "vegetable biryani",
        "hyderabadi biriyani" or "hyderabadi biryani" => "hyderabadi biryani",
        "chicken 65 biriyani" or "chicken 65 biryani" => "chicken biryani",
        "chicken burger" => "chicken burger",
        "veg burger" => "vegetarian burger",
        "cheese burger" => "cheeseburger",
        "chicken pizza" => "pizza",
        "veg pizza" => "pizza",
        "french fries" => "french fries",
        "sandwich" => "club sandwich",
        "shawarma" => "shawarma",
        "grilled chicken" => "grilled chicken",
        "chicken nuggets" => "chicken nugget",
        "samosa" => "samosa",
        "puffs" => "puff pastry",
        "chicken 65" => "chicken 65",
        "chicken lollipop" => "chicken lollipop",
        "onion pakoda" => "onion bhaji",
        "bajji" => "pakora",
        "popcorn" => "popcorn",
        "gulab jamun" => "gulab jamun",
        "ice cream" => "ice cream scoop",
        "brownie" => "brownie",
        "chocolate cake" => "chocolate cake",
        "falooda" => "falooda",
        "fruit salad" => "fruit salad",
        "kulfi" => "kulfi",
        "fresh lime juice" => "lime juice",
        "orange juice" => "orange juice",
        "apple juice" => "apple juice",
        "mango juice" => "mango juice",
        "badam milk" => "badam milk",
        "rose milk" => "rose milk",
        "cold coffee" => "cold coffee",
        "milkshake" => "milkshake",
        "soft drinks" => "soft drink glass",
        "water bottle" => "bottled water",
        _ => foodName
    };

    public static string Slugify(string name)
    {
        var slug = name.ToLowerInvariant();
        foreach (var c in new[] { ' ', '-', '/', '_', '&', '.', '\'' })
            slug = slug.Replace(c, '-');
        slug = System.Text.RegularExpressions.Regex.Replace(slug, "[^a-z0-9-]+", "");
        slug = System.Text.RegularExpressions.Regex.Replace(slug, "-+", "-").Trim('-');
        return slug;
    }
}