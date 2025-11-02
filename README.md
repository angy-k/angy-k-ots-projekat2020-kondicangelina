# EShoppy - E-Commerce System

## Project Overview

**EShoppy** is a comprehensive e-commerce system developed as an academic project for the **Software Testing**, which demonstrates advanced software engineering principles, test-driven development, and modular system architecture.

The system enables users and organizations to:
- **Buy and sell products** through an online marketplace
- **Process transactions** with multiple payment options
- **Manage financial operations** including currency conversion and credit systems
- **Handle complex business logic** with discount calculations and validation rules

---

## System Architecture

The project follows a **modular architecture** divided into 4 main modules:

### 1. **Financial Module**
- **Currency System**: Multi-currency support (RSD, EUR, USD, AUD, KWD)
- **Banking Operations**: Account management, credit processing
- **Payment Processing**: Balance management and currency conversion
- **Key Classes**: `FinanceManager`, `Account`, `Bank`, `Credit`, `Currency`

### 2. **Sales Module**
- **Product Management**: Product catalog with state tracking (new/used)
- **Offer System**: Product bundles with automatic pricing
- **Transport Management**: Shipping options with cost calculations
- **Key Classes**: `SalesManager`, `Product`, `Offer`, `Transport`

### 3. **User Module**
- **Client Management**: Users and organizations with different business rules
- **Account Operations**: Complex AddFunds logic with validation
- **Transaction History**: Search and filtering capabilities
- **Key Classes**: `ClientManager`, `User`, `Organization`, `ShoppingClient`

### 4. **Transaction Module**
- **Payment Types**: Full payment vs 3-month installments
- **Discount System**: Complex cumulative discount calculations
- **Business Rules**: Age discounts, seasonal promotions, quantity discounts
- **Key Classes**: `TransactionManager`, `Transaction`, `TransactionType`

---

## Testing Strategy

The project implements **comprehensive test coverage** exceeding academic requirements:

| Test Type | Required | Implemented |
|-----------|----------|-------------|
| **Total Tests** | 60 | **149** |
| **Classic Unit Tests** | 30 | **89** |
| **Parametrized Tests** | 15 | **35** |
| **Mock/Fake Tests** | 10 | **21** |
| **NSubstitute Tests** | 5 | **5** |

### Test Organization:
- **Financial Module Tests**: 45 tests
- **Sales Module Tests**: 30 tests
- **User Module Tests**: 30 tests
- **Transaction Module Tests**: 28 tests
- **Additional Tests**: 16 tests

---

## Getting Started

### Prerequisites

Ensure you have the following installed:
- **.NET 8.0 SDK** or later
- **Visual Studio 2022** or **Visual Studio Code**
- **Git** (optional)

### Installation & Setup

1. **Clone or Download the Project**
   ```bash
   # If using Git
   git clone <repository-url>
   cd ots-projekat2020-kondicangelina
   
   # Or download and extract the ZIP file
   ```

2. **Navigate to Project Directory**
   ```bash
   cd /path/to/ots-projekat2020-kondicangelina
   ```

3. **Restore Dependencies**
   ```bash
   dotnet restore
   ```
   *This command downloads all required NuGet packages including NUnit and NSubstitute.*

4. **Build the Solution**
   ```bash
   dotnet build
   ```
   *Compiles both the main EShoppy library and the test project.*

5. **Verify Installation**
   ```bash
   dotnet build --configuration Release
   ```
   *Ensures the project builds successfully in release mode.*

---

## Running Tests

### Run All Tests
```bash
dotnet test
```
*Executes all 149 tests across all modules.*

### Run Tests with Detailed Output
```bash
dotnet test --logger "console;verbosity=normal"
```
*Shows detailed test execution information and results.*

### Run Tests for Specific Module
```bash
# Financial Module Tests
dotnet test --filter "FullyQualifiedName~FinancialModuleTests"

# Sales Module Tests  
dotnet test --filter "FullyQualifiedName~SalesModuleTests"

# User Module Tests
dotnet test --filter "FullyQualifiedName~UserModuleTests"

# Transaction Module Tests
dotnet test --filter "FullyQualifiedName~TransactionModuleTests"
```

### Run Tests by Category
```bash
# Run only Parametrized Tests
dotnet test --filter "TestCategory=Parametrized"

# Run only NSubstitute Tests
dotnet test --filter "TestCategory=NSubstitute"
```

### Generate Test Report
```bash
dotnet test --logger "trx;LogFileName=TestResults.trx"
```
*Creates a detailed test report in XML format.*

---

## Project Structure

```
ots-projekat2020-kondicangelina/
├── EShoppy/                          # Main Library Project
│   ├── Financial Module/             # Financial operations
│   │   ├── Interfaces/              # Financial interfaces
│   │   ├── FinanceManager.cs        # Main financial controller
│   │   ├── Account.cs               # Account management
│   │   ├── Bank.cs                  # Banking operations
│   │   ├── Credit.cs                # Credit system
│   │   └── Currency classes/        # Multi-currency support
│   ├── Sales Module/                # Sales operations
│   │   ├── Interfaces/              # Sales interfaces
│   │   ├── SalesManager.cs          # Main sales controller
│   │   ├── Product.cs               # Product management
│   │   ├── Offer.cs                 # Offer system
│   │   └── Transport.cs             # Shipping management
│   ├── User Module/                 # User management
│   │   ├── Interfaces/              # User interfaces
│   │   ├── ClientManager.cs         # Main user controller
│   │   ├── User.cs                  # Individual users
│   │   └── Organization.cs          # Business entities
│   └── Transactional Module/        # Transaction processing
│       ├── Interfaces/              # Transaction interfaces
│       ├── TransactionManager.cs    # Main transaction controller
│       ├── Transaction.cs           # Transaction entities
│       └── TransactionType.cs       # Payment types
├── EBazaar.UnitTests/               # Test Project
│   ├── FinancialModuleTests/        # Financial tests
│   ├── SalesModuleTests/            # Sales tests  
│   ├── UserModuleTests/             # User tests
│   └── TransactionModuleTests/      # Transaction tests
├── Eshoppy_template_filled.xlsx     # Complete test documentation
├── EShoppy_AngelinaKondic.pdf       # Original requirements
└── README.md                        # This file
```

---

## Business Logic Highlights

### Complex AddFunds Logic
- **Currency Conversion**: Automatic conversion to RSD base currency
- **Organization Minimum**: 10,000 RSD minimum deposit for organizations
- **Credit Priority**: Credit debt payment takes priority over balance addition
- **Email Notifications**: Automated confirmations for all operations

### Advanced Discount System
- **Age Discount**: 12% for offers older than 6 months
- **Seasonal Discount**: 5% for December/January purchases
- **Quantity Discount**: 5% for offers with more than 3 products
- **Cumulative**: All discounts can be combined

### Multi-Currency Support
- **Base Currency**: Serbian Dinar (RSD) - Value: 1.0
- **Euro (EUR)**: Value: 117.0 RSD
- **US Dollar (USD)**: Value: 110.0 RSD
- **Australian Dollar (AUD)**: Value: 72.0 RSD
- **Kuwaiti Dinar (KWD)**: Value: 360.0 RSD

---

## Documentation

- **EShoppy_template_filled.xlsx**: Complete test documentation with 149 test cases
- **EShoppy_AngelinaKondic.pdf**: Original project requirements and specifications
- **Code Comments**: Inline documentation throughout the codebase
- **Interface Documentation**: Clear contracts for all system components

---

## Troubleshooting

### Common Issues

**Build Errors:**
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

**Test Failures:**
```bash
# Run tests with verbose output to see details
dotnet test --logger "console;verbosity=detailed"
```

**Missing Dependencies:**
```bash
# Restore NuGet packages
dotnet restore --force
```

**IDE Issues:**
- Restart Visual Studio/VS Code
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Rebuild solution: `Ctrl+Shift+B`

---
