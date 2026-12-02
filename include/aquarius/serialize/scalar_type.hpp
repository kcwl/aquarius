#pragma once
#include <cstdint>
#include <string>
#include <vector>
#include <map>

namespace aquarius
{
	template <typename T>
	struct fixed
	{
		using value_type = T;

		T value;
	};

	using int32 = uint32_t;
	using uint32 = uint32_t;
	using sint32 = int32_t;
	using int64 = uint64_t;
	using uint64 = uint64_t;
	using sint64 = int64_t;
	using fixed32 = fixed<uint32_t>;
	using fixed64 = fixed<uint64_t>;

	using string = std::string;
	using bytes = std::vector<char>;

	template<typename T>
	using vector = std::vector<T>;

	template<typename L, typename R>
	using map = std::map<L, R>;
} // namespace aquarius
