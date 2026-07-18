CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    Description TEXT NOT NULL,
    Icon TEXT NOT NULL,
    IsActive INTEGER NOT NULL
);
CREATE TABLE TopicGroups (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    Description TEXT NOT NULL,
    Focus TEXT NOT NULL,
    IsActive INTEGER NOT NULL
);
CREATE TABLE CatalogItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL UNIQUE,
    CategoryId INTEGER NOT NULL,
    TopicGroupId INTEGER NOT NULL,
    ShortDescription TEXT NOT NULL,
    Details TEXT NOT NULL,
    MainInfo TEXT NOT NULL,
    SecondaryInfo TEXT NOT NULL,
    NumericValue NUMERIC NOT NULL,
    Rating REAL NOT NULL,
    IsFeatured INTEGER NOT NULL,
    IsAccessible INTEGER NOT NULL,
    Tag TEXT NOT NULL,
    FOREIGN KEY(CategoryId) REFERENCES Categories(Id),
    FOREIGN KEY(TopicGroupId) REFERENCES TopicGroups(Id)
);
CREATE TABLE SavedPlans (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    PlanCode TEXT NOT NULL UNIQUE,
    CatalogItemId INTEGER NOT NULL,
    VisitorName TEXT NOT NULL,
    Email TEXT NOT NULL,
    PlannedDate TEXT NOT NULL,
    Status TEXT NOT NULL,
    Notes TEXT NOT NULL,
    CreatedOn TEXT NOT NULL,
    FOREIGN KEY(CatalogItemId) REFERENCES CatalogItems(Id)
);
CREATE TABLE Reviews (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CatalogItemId INTEGER NOT NULL,
    AuthorName TEXT NOT NULL,
    Rating INTEGER NOT NULL,
    Comment TEXT NOT NULL,
    CreatedOn TEXT NOT NULL,
    FOREIGN KEY(CatalogItemId) REFERENCES CatalogItems(Id)
);
