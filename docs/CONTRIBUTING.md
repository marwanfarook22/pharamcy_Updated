# Contributing Guidelines

Thank you for your interest in contributing to the Pharmacy Inventory Management System!

## Table of Contents

1. [Code of Conduct](#code-of-conduct)
2. [Getting Started](#getting-started)
3. [Development Workflow](#development-workflow)
4. [Code Style Guidelines](#code-style-guidelines)
5. [Git Workflow](#git-workflow)
6. [Pull Request Process](#pull-request-process)
7. [Testing Guidelines](#testing-guidelines)
8. [Documentation](#documentation)
9. [Bug Reporting](#bug-reporting)
10. [Feature Requests](#feature-requests)

## Code of Conduct

- Be respectful and inclusive
- Provide constructive feedback
- Help others learn and grow
- Follow the project's coding standards

## Getting Started

### 1. Fork the Repository

1. Fork the repository on GitHub
2. Clone your fork locally:
   ```bash
   git clone https://github.com/your-username/SdwGS.git
   cd SdwGS
   ```

### 2. Set Up Development Environment

Follow the [Getting Started Guide](GETTING_STARTED.md) to set up your development environment.

### 3. Create a Branch

Create a branch for your work:

```bash
git checkout -b feature/your-feature-name
# or
git checkout -b fix/your-bug-fix
```

## Development Workflow

### 1. Make Changes

- Write clean, readable code
- Follow existing code patterns
- Add comments for complex logic
- Update documentation as needed

### 2. Test Your Changes

- Test locally before committing
- Ensure all existing tests pass
- Add tests for new features
- Test edge cases

### 3. Commit Changes

Write clear, descriptive commit messages:

```bash
git add .
git commit -m "Add feature: User profile page"
```

**Commit Message Format:**

```
<type>: <subject>

<body (optional)>

<footer (optional)>
```

**Types:**

- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes (formatting)
- `refactor`: Code refactoring
- `test`: Test additions/changes
- `chore`: Maintenance tasks

**Examples:**

```
feat: Add coupon validation endpoint

Add endpoint to validate coupon codes before applying to orders.
Includes validation for expiry, usage limits, and minimum purchase.

fix: Resolve FEFO batch selection issue

Fixed bug where batches were not sorted correctly by expiry date.

docs: Update API documentation

Added missing endpoint documentation for refund requests.
```

### 4. Push Changes

```bash
git push origin feature/your-feature-name
```

## Code Style Guidelines

### Backend (C#)

#### Naming Conventions

- **Classes**: PascalCase (`MedicineController`)
- **Methods**: PascalCase (`GetMedicine`)
- **Variables**: camelCase (`medicineId`)
- **Constants**: UPPER_CASE (`MAX_RETRY_COUNT`)
- **Private fields**: camelCase with underscore (`_context`)

#### Code Formatting

- Use 4 spaces for indentation
- Use meaningful variable names
- Keep methods focused (single responsibility)
- Maximum method length: 50 lines (guideline)

#### Example

```csharp
public class MedicinesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MedicinesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MedicineDto>> GetMedicine(int id)
    {
        var medicine = await _context.Medicines
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (medicine == null)
        {
            return NotFound();
        }

        return Ok(MapToDto(medicine));
    }
}
```

### Frontend (React/JavaScript)

#### Naming Conventions

- **Components**: PascalCase (`MedicineList.jsx`)
- **Functions**: camelCase (`fetchMedicines`)
- **Variables**: camelCase (`medicineId`)
- **Constants**: UPPER_CASE (`API_BASE_URL`)

#### Code Formatting

- Use 2 spaces for indentation
- Use meaningful variable names
- Keep components focused
- Extract reusable logic to hooks

#### Example

```jsx
const MedicineList = () => {
  const [medicines, setMedicines] = useState([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    fetchMedicines();
  }, []);

  const fetchMedicines = async () => {
    setLoading(true);
    try {
      const response = await medicinesAPI.getAll();
      setMedicines(response.data);
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <LoadingSpinner />;

  return (
    <div>
      {medicines.map((medicine) => (
        <MedicineCard key={medicine.id} medicine={medicine} />
      ))}
    </div>
  );
};
```

## Git Workflow

### Branch Naming

- `feature/feature-name` - New features
- `fix/bug-description` - Bug fixes
- `docs/documentation-update` - Documentation
- `refactor/refactoring-description` - Refactoring
- `test/test-description` - Tests

### Commit Frequency

- Commit often with meaningful messages
- Each commit should represent a logical change
- Don't commit broken code
- Don't commit large files or sensitive data

### Keeping Up to Date

Regularly sync with the main branch:

```bash
git checkout main
git pull origin main
git checkout feature/your-feature-name
git merge main
# or
git rebase main
```

## Pull Request Process

### 1. Before Submitting

- [ ] Code follows style guidelines
- [ ] All tests pass
- [ ] Documentation updated
- [ ] No console.logs or debug code
- [ ] No sensitive data committed

### 2. Create Pull Request

1. Push your branch to your fork
2. Create Pull Request on GitHub
3. Fill out the PR template:
   - Description of changes
   - Related issues
   - Testing performed
   - Screenshots (if UI changes)

### 3. PR Title Format

```
<type>: <description>
```

Examples:

- `feat: Add user profile page`
- `fix: Resolve FEFO batch selection bug`
- `docs: Update API documentation`

### 4. PR Description Template

```markdown
## Description

Brief description of changes

## Type of Change

- [ ] Bug fix
- [ ] New feature
- [ ] Documentation update
- [ ] Refactoring
- [ ] Other

## Testing

Describe testing performed

## Checklist

- [ ] Code follows style guidelines
- [ ] Tests added/updated
- [ ] Documentation updated
- [ ] No breaking changes
```

### 5. Review Process

- Maintainers will review your PR
- Address review comments
- Update PR as needed
- Once approved, PR will be merged

## Testing Guidelines

### Backend Testing

- Test all endpoints
- Test edge cases
- Test error scenarios
- Test authorization

### Frontend Testing

- Test component rendering
- Test user interactions
- Test API integration
- Test error handling

### Manual Testing

- Test in different browsers
- Test on different screen sizes
- Test with different user roles
- Test error scenarios

## Documentation

### When to Update Documentation

- Adding new features
- Changing API endpoints
- Modifying database schema
- Changing configuration
- Adding new dependencies

### Documentation Files

- Update relevant `.md` files in `docs/`
- Update API documentation
- Update code comments
- Update README if needed

## Bug Reporting

### Before Reporting

1. Check if bug already exists
2. Verify it's a bug, not a feature request
3. Try to reproduce the bug
4. Check recent changes

### Bug Report Template

```markdown
## Description

Clear description of the bug

## Steps to Reproduce

1. Step one
2. Step two
3. Step three

## Expected Behavior

What should happen

## Actual Behavior

What actually happens

## Environment

- OS: [e.g., Windows 10]
- Browser: [e.g., Chrome 120]
- Version: [e.g., 1.0.0]

## Screenshots

If applicable

## Additional Context

Any other relevant information
```

## Feature Requests

### Before Requesting

1. Check if feature already exists
2. Check if it's planned
3. Consider if it fits the project scope

### Feature Request Template

```markdown
## Feature Description

Clear description of the feature

## Use Case

Why is this feature needed?

## Proposed Solution

How should it work?

## Alternatives Considered

Other solutions you've considered

## Additional Context

Any other relevant information
```

## Code Review Guidelines

### For Reviewers

- Be constructive and respectful
- Explain reasoning for suggestions
- Approve when code is good
- Request changes when needed

### For Authors

- Respond to all comments
- Make requested changes
- Ask questions if unclear
- Be open to feedback

## Questions?

- Check existing documentation
- Search existing issues
- Ask in discussions
- Contact maintainers

## Recognition

Contributors will be recognized in:

- README.md
- Release notes
- Project documentation

Thank you for contributing! 🎉

---

For more information:

- [Getting Started Guide](GETTING_STARTED.md)
- [API Documentation](API_DOCUMENTATION.md)
- [Architecture Guide](ARCHITECTURE.md)
