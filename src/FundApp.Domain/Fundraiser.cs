using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace FundApp.Domain;


public sealed class Fundraiser
{
    public Fundraiser(Guid ownerId, string title, string story, long goalCents)
    {
        if (goalCents <= 0)
        {
            throw new DomainException("Goal amount must be over 0!");
            
        }

        var trimedTitle =title.Trim();

        if(trimedTitle.Length < 5 || trimedTitle.Length > 120 )
        {
            throw new DomainException("Title must be 5 to 120 characters");
        }
    
        var wordCount = story.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        
        if(wordCount >= 501)
        {
            throw new DomainException("Story can have at most 500 words");
        }

        OwnerId = ownerId;
        Title = trimedTitle;
        Story = story;
        GoalCents = goalCents;

    }
    public FundraiserStatus Status {get; private set;} = FundraiserStatus.Draft;

    private readonly List<FundraiserImage> _images =[];

    public IReadOnlyList<FundraiserImage> Images => _images;

    public void Publish()
    {
        if (Status != FundraiserStatus.Draft)
        
        {
            throw new DomainException("Only a draft can be pusblished.");
            
        }
        if (_images.Count == 0)
        {
            throw new DomainException("Add at leart one picture before publishing.");
        }
           Status = FundraiserStatus.Active;

        
    }

    public void Cancel()
    {
        if (Status == FundraiserStatus.Completed || Status == FundraiserStatus.Cancelled)
        {
           throw new DomainException("This fundraiser has already ended.");
        }

        Status = FundraiserStatus.Cancelled;
        
    }

    public void Close()
    {
        if (Status != FundraiserStatus.Active)
        {
            throw new DomainException("Only a draft can be published.");
        }

        Status = FundraiserStatus.Completed;

    }

    public void SetImage(int position, string fileName)
    {
        
        if( position < 1 || position > 3)
        {
            throw new DomainException("Picture position must be 1, 2 or 3.");
         
            
        }
        _images.RemoveAll(image => image.Position == position);
         _images.Add(new FundraiserImage(position, fileName));
         
        
        
    }
    public Guid Id {get; private set;} = Guid.CreateVersion7();
    public Guid OwnerId {get; private set;}
    public string Title {get; private set;}

    public string Story { get; private set;}
    public long GoalCents {get; private set;}

}