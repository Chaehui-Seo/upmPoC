#import <Foundation/Foundation.h>

NS_ASSUME_NONNULL_BEGIN

@interface UPMPoCNativeNotifyPayload : NSObject

+ (instancetype)notifyWithIdentifier:(NSString *)identifier value:(NSDictionary *)value;

- (instancetype)initWithIdentifier:(NSString *)identifier value:(NSDictionary *)value;
- (void)notifyMessage;

@end

NS_ASSUME_NONNULL_END
