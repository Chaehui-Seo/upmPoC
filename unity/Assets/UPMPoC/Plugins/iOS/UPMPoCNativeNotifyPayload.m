#import "UPMPoCNativeNotifyPayload.h"

static NSString *const kObjectName = @"UPMPoC";
static NSString *const kFunctionName = @"NotifyMessage";
static NSString *const kIdentifierKey = @"identifier";
static NSString *const kValueKey = @"value";

extern void UnitySendMessage(const char *, const char *, const char *);

@implementation UPMPoCNativeNotifyPayload
{
    NSString *_identifier;
    NSDictionary *_value;
}

+ (instancetype)notifyWithIdentifier:(NSString *)identifier value:(NSDictionary *)value
{
    return [[self alloc] initWithIdentifier:identifier value:value];
}

- (instancetype)initWithIdentifier:(NSString *)identifier value:(NSDictionary *)value
{
    self = [super init];
    if (self) {
        _identifier = [identifier copy];
        _value = [value copy];
    }
    return self;
}

- (void)notifyMessage
{
    NSDictionary *dict = @{
        kIdentifierKey: _identifier ?: @"",
        kValueKey: _value ?: @{}
    };

    NSData *jsonData = [NSJSONSerialization dataWithJSONObject:dict options:0 error:nil];
    NSString *jsonString = [[NSString alloc] initWithData:jsonData encoding:NSUTF8StringEncoding];

    UnitySendMessage(
        [kObjectName UTF8String],
        [kFunctionName UTF8String],
        [jsonString UTF8String]
    );
}

@end
