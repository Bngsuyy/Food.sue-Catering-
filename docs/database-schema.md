# Database overview

Food.sue uses Entity Framework Core with SQL Server. Migrations live in
`src/Catering.Web/Migrations`; the model configuration in `AppDbContext` is the
source of truth.

## Main areas

- **Identity:** `Users`, `CatererProfiles`
- **Catalog:** `MenuItems`, `MenuTags`, `MenuItemTags`
- **Customization:** `CustomizationGroups`, `CustomizationOptions`
- **Shopping:** `Carts`, `CartItems`, `CartItemCustomizations`, `Coupons`
- **Ordering:** `Orders`, `OrderItems`, `OrderItemCustomizations`
- **Engagement:** `Ratings`, `FavoriteMenus`, `FavoriteCaterers`, `Notifications`
- **Communication:** `CallSessions`, `ChatMessages`, `EmailLogs`
- **Operations:** `PaymentTransactions`, `SystemLogs`

## Key relationships

- A user may own one caterer profile.
- A caterer owns many menu items and receives many orders.
- A menu item may have many tags and customization groups.
- A user owns carts, places orders, saves favorites, and submits ratings.
- Orders retain item and customization snapshots so historical totals remain stable.
- Each order item can be rated once by a user.
- Call sessions belong to an order and contain chat messages.

## Data safety choices

- Passwords are stored as BCrypt hashes.
- Payment is a classroom simulation; only the last four card digits are persisted.
- Price and name snapshots protect order history from later catalog changes.
- Generated receipts, uploaded menu images, and local configuration are ignored by Git.
