#import <Foundation/Foundation.h>

#import "UPMPoCNativeCallbackPayload.h"
#import "UPMPoCNativeNotifyPayload.h"

#ifndef UPMPoCNativeInterface_h
#define UPMPoCNativeInterface_h

#define UPMPOC_EXTERNC extern "C"

NSString* UPMPoCMakeNSString (const char* string);
char* UPMPoCMakeCString(NSString *str);

#if __cplusplus
UPMPOC_EXTERNC
{
#endif /* __cplusplus */

    void upmpoc_showAlert();

#if __cplusplus
}
#endif /* __cplusplus */

#endif /* UPMPoCNativeInterface_h */
